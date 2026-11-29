using PitWallTryIt.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PitWallTryIt
{
    public partial class Member : System.Web.UI.Page
    {

        // 2025 grid: car number + driver name
        private static readonly string[][] Drivers =
        {
            new[] { "1",  "Max Verstappen" },   new[] { "22", "Yuki Tsunoda" },
            new[] { "4",  "Lando Norris" },     new[] { "81", "Oscar Piastri" },
            new[] { "16", "Charles Leclerc" },  new[] { "44", "Lewis Hamilton" },
            new[] { "63", "George Russell" },   new[] { "12", "Kimi Antonelli" },
            new[] { "14", "Fernando Alonso" },  new[] { "18", "Lance Stroll" },
            new[] { "10", "Pierre Gasly" },     new[] { "43", "Franco Colapinto" },
            new[] { "7",  "Jack Doohan" },      new[] { "23", "Alexander Albon" },
            new[] { "55", "Carlos Sainz" },     new[] { "6",  "Isack Hadjar" },
            new[] { "30", "Liam Lawson" },      new[] { "27", "Nico Hulkenberg" },
            new[] { "5",  "Gabriel Bortoleto" },new[] { "31", "Esteban Ocon" },
            new[] { "87", "Oliver Bearman" }
        };

        private string UserName { get { return User.Identity.Name; } }


        protected void Page_Load(object sender, EventArgs e)
        {
          
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            if (!IsPostBack)
            {
                string safeName = HttpUtility.HtmlEncode(UserName);
                litUser.Text = safeName;
                litAccountUser.Text = safeName;

                FillDriverList(ddlP1);
                FillDriverList(ddlP2);
                FillDriverList(ddlP3);

                LoadAccountInfo();
                BindMyPicks();
                BindLeaderboard();
            }
        }

        protected void btnSubmitPicks_Click(object sender, EventArgs e)
        {
            string race = txtRace.Text.Trim();
            int raceNum;
            if (!int.TryParse(race, out raceNum) || raceNum <= 0)
            {
                ShowMsg(lblPicks, "Enter a race session key, like 9693.", false);
                return;
            }

            string p1 = ddlP1.SelectedValue, p2 = ddlP2.SelectedValue, p3 = ddlP3.SelectedValue;
            if (p1 == "" || p2 == "" || p3 == "")
            {
                ShowMsg(lblPicks, "Choose a driver for P1, P2 and P3.", false);
                return;
            }
            if (p1 == p2 || p1 == p3 || p2 == p3)
            {
                ShowMsg(lblPicks, "Each podium spot needs a different driver.", false);
                return;
            }


            if (!AccountStore.SaveMemberPick(UserName, race, int.Parse(p1), int.Parse(p2), int.Parse(p3)))
            {

                ShowMsg(lblPicks, "Only member accounts can save picks. Log in with a member account.", false);
                return;
            }

            // Send to the Fantasy League service
            string serviceMsg;
            bool serviceOk = true;
            try
            {
                using (var client = new FantasyRef.FantasyLeagueServiceClient())
                {
                    client.RegisterPlayer(UserName); // returns "already registered" after
                    serviceMsg = client.SubmitPicks(UserName, race, int.Parse(p1), int.Parse(p2), int.Parse(p3));
                }
                serviceOk = !serviceMsg.StartsWith("Error", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                serviceOk = false;
                serviceMsg = "Fantasy League service is offline, so the league will update once it is back.";
            }

            ShowMsg(lblPicks, "Saved to your account: P1 " + DriverName(p1) + ", P2 " + DriverName(p2)
                + ", P3 " + DriverName(p3) + ".<br/>" + HttpUtility.HtmlEncode(serviceMsg), serviceOk);

            BindMyPicks();
            BindLeaderboard();
        }

        private void BindMyPicks()
        {
            gvMyPicks.DataSource = AccountStore.GetMemberPicks(UserName)
                .Select(p => new
                {
                    Race = p.Race,
                    P1 = DriverName(p.P1.ToString()),
                    P2 = DriverName(p.P2.ToString()),
                    P3 = DriverName(p.P3.ToString()),
                    Saved = p.Saved
                }).ToList();
            gvMyPicks.DataBind();
        }

        // ---------------- 2. Leaderboard ----------------

        protected void btnRefreshBoard_Click(object sender, EventArgs e)
        {
            BindLeaderboard();
        }

        private void BindLeaderboard()
        {
            var rows = new List<object>();
            lblBoard.Text = "";
            try
            {
                string[] lines;
                using (var client = new FantasyRef.FantasyLeagueServiceClient())
                {
                    lines = client.GetLeaderboard();
                }

                // Service lines
                var rx = new Regex(@"^(\d+)\.\s+(.+?)\s+-\s+(-?\d+)\s+pts\s+\((\d+)\s+exact\)$");
                foreach (string line in lines ?? new string[0])
                {
                    Match m = rx.Match(line.Trim());
                    if (!m.Success) continue;
                    string player = m.Groups[2].Value;
                    rows.Add(new
                    {
                        Pos = m.Groups[1].Value,
                        Player = player,
                        Points = m.Groups[3].Value,
                        Exact = m.Groups[4].Value,
                        IsMe = string.Equals(player, UserName, StringComparison.OrdinalIgnoreCase)
                    });
                }
                if (rows.Count == 0) lblBoard.Text = "No players in the league yet. Lock in picks to be first.";
            }
            catch (Exception)
            {
                lblBoard.Text = "Standings are unavailable right now (Fantasy League service is offline).";
            }

            rptBoard.DataSource = rows;
            rptBoard.DataBind();
            rptBoard.Visible = rows.Count > 0;
        }

        // ---------------- 3. My account ----------------

        private void LoadAccountInfo()
        {
            string created = AccountStore.GetMemberCreated(UserName);
            litSince.Text = string.IsNullOrEmpty(created) ? "Unknown" : HttpUtility.HtmlEncode(created);

            // Gaby's cookie component: show saved favorites and pre-pick the favorite driver as P1
            F1Preferences prefs = PreferencesCookie.Load(Request);
            if (prefs == null || (prefs.Driver.Length == 0 && prefs.Team.Length == 0))
            {
                litPrefs.Text = "None saved yet.";
                return;
            }

            litPrefs.Text = HttpUtility.HtmlEncode((prefs.Driver.Length > 0 ? prefs.Driver : "No driver")
                + " / " + (prefs.Team.Length > 0 ? prefs.Team : "No team"));

            ListItem fav = ddlP1.Items.FindByText(prefs.Driver);
            if (fav != null)
            {
                ddlP1.ClearSelection();
                fav.Selected = true;
            }
        }

        protected void btnChangePass_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (txtNewPass.Text.Length < 6)
            {
                ShowMsg(lblPass, "New password must be at least 6 characters.", false);
                return;
            }
            if (txtNewPass.Text == txtOldPass.Text)
            {
                ShowMsg(lblPass, "New password must be different from the current one.", false);
                return;
            }

            // Modifies the Password element in Member.xml
            bool ok = AccountStore.ChangeMemberPassword(UserName, txtOldPass.Text, txtNewPass.Text);
            ShowMsg(lblPass, ok ? "Password updated." : "Current password is wrong.", ok);
        }

        // ---------------- helpers ----------------

        private static void FillDriverList(DropDownList list)
        {
            list.Items.Clear();
            list.Items.Add(new ListItem("-- choose a driver --", ""));
            foreach (string[] d in Drivers)
                list.Items.Add(new ListItem(d[1], d[0]));
        }

        private static string DriverName(string carNumber)
        {
            string[] d = Drivers.FirstOrDefault(x => x[0] == carNumber);
            return d == null ? "#" + carNumber : d[1] + " (#" + carNumber + ")";
        }

        private static void ShowMsg(Label lbl, string html, bool ok)
        {
            lbl.Text = "<span class='" + (ok ? "ok" : "err") + "'>" + html + "</span>";
        }


    }
}