using PitWallSecurity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Security;
using System.Xml.Linq;

namespace PitWallTryIt.Security
{
    public static class AccountStore
    {

        //stores usernames, passwords and checks when users log in 
        private static readonly object FileLock = new object(); // one writer at a time

        private static string MemberPath { get { return HostingEnvironment.MapPath("~/App_Data/Member.xml"); } }
        private static string StaffPath { get { return HostingEnvironment.MapPath("~/App_Data/Staff.xml"); } }

        //XML files if missing for staff and members 
        public static void EnsureFiles()
        {

            lock (FileLock)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(MemberPath));
                if (!File.Exists(MemberPath)) new XDocument(new XElement("Members")).Save(MemberPath);
                if (!File.Exists(StaffPath)) new XDocument(new XElement("Staff")).Save(StaffPath);

            }
            if (!UserExists(StaffPath, "Staff", "TA")) AddUser(StaffPath, "Staff", "TA", "Cse445!");

        }

        //initialize the validation process 
        public static bool ValidateMember(string user, string pass) { return Validate(MemberPath, "Member", user, pass); }
        public static bool ValidateStaff(string user, string pass) { return Validate(StaffPath, "Staff", user, pass); }
        public static bool MemberExists(string user) { return UserExists(MemberPath, "Member", user); }
        public static bool AddMember(string user, string pass) { return AddUser(MemberPath, "Member", user, pass); }
        public static bool AddStaff(string user, string pass) { return AddUser(StaffPath, "Staff", user, pass); }

        //password change for members 
        public static bool ChangeMemberPassword(string user, string oldPass, string newPass)
        {
            if (string.IsNullOrEmpty(newPass)) return false;
            lock (FileLock)
            {
                XDocument doc = XDocument.Load(MemberPath);
                XElement u = Find(doc, "Member", user);
                if (u == null || !PasswordMatches(u, oldPass ?? "")) return false;
                SetPassword(u, newPass);   // new salt + hash (Gabriela Martinez)
                doc.Save(MemberPath);
                return true;
            }
        }

        //=============================== Member Page: accountInfo + fantansy Picks in member.xml by Ayomide oshilaja  ===========================================

        //date when the member signeed up
        public static string GetMemberCreated(string user)
        {
            if (string.IsNullOrWhiteSpace(user)) return "";
            lock (FileLock)
            {
                XElement u = Find(XDocument.Load(MemberPath), "Member", user);
                return u == null ? "" : ((string)u.Element("Created") ?? "");
            }
        }


        // Saves picks under <Picks> for this member
        public static bool SaveMemberPick(string user, string race, int p1, int p2, int p3)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(race)) return false;
            lock (FileLock)
            {
                XDocument doc = XDocument.Load(MemberPath);
                XElement u = Find(doc, "Member", user);
                if (u == null) return false;

                XElement picks = u.Element("Picks");
                if (picks == null) { picks = new XElement("Picks"); u.Add(picks); }

                XElement old = picks.Elements("Pick").FirstOrDefault(p => (string)p.Attribute("Race") == race.Trim());
                if (old != null) old.Remove();

                picks.Add(new XElement("Pick",
                    new XAttribute("Race", race.Trim()),
                    new XAttribute("P1", p1),
                    new XAttribute("P2", p2),
                    new XAttribute("P3", p3),
                    new XAttribute("Saved", DateTime.Now.ToString("yyyy-MM-dd HH:mm"))));
                doc.Save(MemberPath);
                return true;
            }
        }

        // Reads this member's saved picks, newest first
        public static List<MemberPick> GetMemberPicks(string user)
        {
            var list = new List<MemberPick>();
            if (string.IsNullOrWhiteSpace(user)) return list;
            lock (FileLock)
            {
                XElement u = Find(XDocument.Load(MemberPath), "Member", user);
                if (u == null || u.Element("Picks") == null) return list;

                foreach (XElement p in u.Element("Picks").Elements("Pick"))
                {
                    list.Add(new MemberPick
                    {
                        Race = (string)p.Attribute("Race") ?? "",
                        P1 = (int?)p.Attribute("P1") ?? 0,
                        P2 = (int?)p.Attribute("P2") ?? 0,
                        P3 = (int?)p.Attribute("P3") ?? 0,
                        Saved = (string)p.Attribute("Saved") ?? ""
                    });
                }
            }
            return list.OrderByDescending(p => p.Saved).ToList();
        }

        //=============================== Staff Page: manage members in member.xml by Ayomide Oshilaja ===========================================

        // All members with sign-up date and number of picks
        public static List<MemberSummary> GetAllMembers()
        {
            lock (FileLock)
            {
                return XDocument.Load(MemberPath).Root.Elements("Member")
                    .Select(x => new MemberSummary
                    {
                        Username = (string)x.Element("Username") ?? "",
                        Created = (string)x.Element("Created") ?? "",
                        PickCount = x.Element("Picks") == null ? 0 : x.Element("Picks").Elements("Pick").Count()
                    })
                    .OrderBy(m => m.Username, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
        }

        // Removes a member and their picks from Member.xml
        public static bool DeleteMember(string user)
        {
            if (string.IsNullOrWhiteSpace(user)) return false;
            lock (FileLock)
            {
                XDocument doc = XDocument.Load(MemberPath);
                XElement u = Find(doc, "Member", user);
                if (u == null) return false;
                u.Remove();
                doc.Save(MemberPath);
                return true;
            }
        }

        // Staff sets a new password for a member (no old password needed)
        public static bool ResetMemberPassword(string user, string newPass)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(newPass)) return false;
            lock (FileLock)
            {
                XDocument doc = XDocument.Load(MemberPath);
                XElement u = Find(doc, "Member", user);
                if (u == null) return false;
                SetPassword(u, newPass);   // new salt + hash (Gabriela Martinez)
                doc.Save(MemberPath);
                return true;
            }
        }

        private static bool Validate(string path, string tag, string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass)) return false;
            lock (FileLock)
            {
                XDocument doc = XDocument.Load(path);
                XElement u = Find(doc, tag, user);
                if (u == null || !PasswordMatches(u, pass)) return false;

                // account saved before hashing: replace its old encrypted password with a hash (Gabriela Martinez)
                if (u.Element("Salt") == null)
                {
                    SetPassword(u, pass);
                    doc.Save(path);
                }
                return true;
            }
        }

        private static bool UserExists(string path, string tag, string user)
        {
            if (string.IsNullOrWhiteSpace(user)) return false;
            lock (FileLock) { return Find(XDocument.Load(path), tag, user) != null; }
        }


        //adds user to the account
        private static bool AddUser(string path, string tag, string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass)) return false;
            lock (FileLock)
            {
                XDocument doc = XDocument.Load(path);
                if (Find(doc, tag, user) != null) return false;
                XElement u = new XElement(tag, new XElement("Username", user.Trim()));
                SetPassword(u, pass); 
                u.Add(new XElement("Created", DateTime.Now.ToString("yyyy-MM-dd")));
                doc.Root.Add(u);
                doc.Save(path);
                return true;
            }
        }

        //=============================== Password hashing by Gabriela Martinez ===========================================
        // Passwords arent stored directl, each user gets their own random salt and password which combined
        // holds their hash password from PitWallSecurity.dll

        private static void SetPassword(XElement u, string pass)
        {
            string salt = PitWallCrypto.NewSalt();
            u.SetElementValue("Salt", salt);
            u.SetElementValue("Password", PitWallCrypto.HashPassword(pass, salt));
        }
        private static bool PasswordMatches(XElement u, string pass)
        {
            string stored = (string)u.Element("Password") ?? "";
            string salt = (string)u.Element("Salt");

            if (salt != null) return PitWallCrypto.VerifyPassword(pass, salt, stored);

            return stored == PitWallCrypto.Encrypt(pass);
        }

        private static XElement Find(XDocument doc, string tag, string user)
        {
            string name = user.Trim();
            return doc.Root.Elements(tag).FirstOrDefault(x =>
                string.Equals((string)x.Element("Username"), name, StringComparison.OrdinalIgnoreCase));
        }

    }

    // One saved fantasy pick from Member.xml (used by the Member page)
    public class MemberPick
    {
        public string Race { get; set; }
        public int P1 { get; set; }
        public int P2 { get; set; }
        public int P3 { get; set; }
        public string Saved { get; set; }
    }

    // Staff page member table
    public class MemberSummary
    {
        public string Username { get; set; }
        public string Created { get; set; }
        public int PickCount { get; set; }
    }


    // By: Ayomide Oshilaja. Used by Login and Izzy's Create account page section
    public static class AuthHelper
    {

        public static void SignIn(string username, string role, bool persistant)
        {
            DateTime expires = persistant ? DateTime.Now.AddDays(7) : DateTime.Now.AddMinutes(30);
            var ticket = new FormsAuthenticationTicket(1, username, DateTime.Now, expires, persistant, role, FormsAuthentication.FormsCookiePath);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true,
                Path = FormsAuthentication.FormsCookiePath
            };

            if (persistant) cookie.Expires = expires;
            HttpContext.Current.Response.Cookies.Add(cookie);

        }

    }
}