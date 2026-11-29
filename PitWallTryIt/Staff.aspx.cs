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
    public partial class Staff : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            // Web.config already allows only the Staff role; this is a safety net
            if (!User.Identity.IsAuthenticated || !User.IsInRole("Staff"))
            {
                Response.Redirect("~/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            if (!IsPostBack)
            {
                litStaff.Text = HttpUtility.HtmlEncode(User.Identity.Name);
                BindStats();
                BindMembers();
                BindBoard();
            }
        }

        // ---------------- 1. Site stats ----------------

        private void BindStats()
        {
            var members = AccountStore.GetAllMembers();
            litVisitors.Text = (Application["Visitors"] ?? 0).ToString();
            litMemberCount.Text = members.Count.ToString();
            litPickCount.Text = members.Sum(m => m.PickCount).ToString();

            string lastError = Application["LastError"] as string;
            lblLastError.Text = string.IsNullOrEmpty(lastError) ? "No errors since app start." : HttpUtility.HtmlEncode(lastError);
        }

        // ---------------- 2. Manage members ----------------

        private void BindMembers()
        {
            gvMembers.DataSource = AccountStore.GetAllMembers();
            gvMembers.DataBind();
        }

        protected void gvMembers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveMember") return;

            string user = e.CommandArgument as string ?? "";
            bool ok = AccountStore.DeleteMember(user);
            ShowMsg(lblMembers, ok ? "Removed " + HttpUtility.HtmlEncode(user) + " from Member.xml."
                                   : "Could not find " + HttpUtility.HtmlEncode(user) + ".", ok);

            BindMembers();
            BindStats();
        }

        protected void btnResetPass_Click(object sender, EventArgs e)
        {
            string user = txtResetUser.Text.Trim();
            if (user.Length == 0)
            {
                ShowMsg(lblReset, "Enter a username.", false);
                return;
            }
            if (txtResetPass.Text.Length < 6)
            {
                ShowMsg(lblReset, "New password must be at least 6 characters.", false);
                return;
            }

            bool ok = AccountStore.ResetMemberPassword(user, txtResetPass.Text);
            ShowMsg(lblReset, ok ? "Password reset for " + HttpUtility.HtmlEncode(user) + "."
                                 : "No member named " + HttpUtility.HtmlEncode(user) + ".", ok);
            if (ok) txtResetUser.Text = "";
        }

        // ---------------- 3. Score a race ----------------

        protected void btnScore_Click(object sender, EventArgs e)
        {
            int raceNum;
            string race = txtScoreRace.Text.Trim();
            if (!int.TryParse(race, out raceNum) || raceNum <= 0)
            {
                ShowMsg(lblScore, "Enter a race session key, like 9693.", false);
                return;
            }

            try
            {
                string msg;
                using (var client = new FantasyRef.FantasyLeagueServiceClient())
                {
                    msg = client.ScoreRace(race);
                }
                ShowMsg(lblScore, HttpUtility.HtmlEncode(msg), !msg.StartsWith("Error", StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception)
            {
                ShowMsg(lblScore, "Fantasy League service is offline. Start PitWallServices and try again.", false);
            }

            BindBoard();
        }

        private void BindBoard()
        {
            try
            {
                string[] lines;
                using (var client = new FantasyRef.FantasyLeagueServiceClient())
                {
                    lines = client.GetLeaderboard();
                }
                lblBoard.Text = string.Join("<br/>", (lines ?? new string[0]).Select(l => HttpUtility.HtmlEncode(l)));
            }
            catch (Exception)
            {
                lblBoard.Text = "Standings are unavailable right now (Fantasy League service is offline).";
            }
        }

        // ---------------- 4. Add staff account ----------------

        protected void btnAddStaff_Click(object sender, EventArgs e)
        {
            string user = txtNewStaff.Text.Trim();
            if (!Regex.IsMatch(user, @"^[A-Za-z0-9_]{3,20}$"))
            {
                ShowMsg(lblAddStaff, "Username must be 3 to 20 letters, numbers or _.", false);
                return;
            }
            if (txtNewStaffPass.Text.Length < 6)
            {
                ShowMsg(lblAddStaff, "Password must be at least 6 characters.", false);
                return;
            }

            bool ok = AccountStore.AddStaff(user, txtNewStaffPass.Text);
            ShowMsg(lblAddStaff, ok ? "Staff account " + HttpUtility.HtmlEncode(user) + " added to Staff.xml."
                                    : "A staff account named " + HttpUtility.HtmlEncode(user) + " already exists.", ok);
            if (ok) txtNewStaff.Text = "";
        }

        // ---------------- helpers ----------------

        private static void ShowMsg(Label lbl, string html, bool ok)
        {
            lbl.Text = "<span class='" + (ok ? "ok" : "err") + "'>" + html + "</span>";
        }


    }
    
}