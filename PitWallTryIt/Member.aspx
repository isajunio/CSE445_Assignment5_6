<%@ Page Title="Call the podium | Pit Wall" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="PitWallTryIt.Member" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%-- Member page (Assignment 6). Provider: Ayomide Oshilaja.
         Only logged-in users can open it (Forms authorization in Web.config: deny users="?").
         Uses: Fantasy League service (A3), Member.xml (AccountStore), Gaby's PreferencesCookie, Forms auth. --%>

    <section class="hero">
        <div class="eyebrow yellow">Members only · Call the podium</div>
        <h1>Welcome back, <span class="accent"><asp:Literal ID="litUser" runat="server" />.</span></h1>
        <p class="lead">Pick the top 3 for a race, climb the standings and manage your account.</p>
    </section>

    <%-- ===== 1. Fantasy picks form ===== --%>
    <section class="section" id="picks">
        <div class="card">
            <span class="card-num">01</span>
            <h2>Call the podium</h2>
            <p class="muted">Choose who finishes P1, P2 and P3. Picks are saved to your account (Member.xml) and sent to the Fantasy League service.</p>

            <label>Race session key (9693 = Australia 2025)</label>
            <asp:TextBox ID="txtRace" runat="server" Text="9693" MaxLength="6" />

            <div class="form-row">
                <div>
                    <label>P1 (winner)</label>
                    <asp:DropDownList ID="ddlP1" runat="server" />
                </div>
                <div>
                    <label>P2</label>
                    <asp:DropDownList ID="ddlP2" runat="server" />
                </div>
                <div>
                    <label>P3</label>
                    <asp:DropDownList ID="ddlP3" runat="server" />
                </div>
            </div>

            <asp:Button ID="btnSubmitPicks" runat="server" Text="Lock in picks" CssClass="btn btn-yellow"
                OnClick="btnSubmitPicks_Click" CausesValidation="false" />
            <asp:Label ID="lblPicks" runat="server" CssClass="output" />

            <h3 style="margin-top:22px;">My saved picks</h3>
            <div class="table-wrap">
                <asp:GridView ID="gvMyPicks" runat="server" AutoGenerateColumns="false" CssClass="board"
                    GridLines="None" EmptyDataText="No picks yet. Lock some in above.">
                    <Columns>
                        <asp:BoundField DataField="Race" HeaderText="Race" />
                        <asp:BoundField DataField="P1" HeaderText="P1" />
                        <asp:BoundField DataField="P2" HeaderText="P2" />
                        <asp:BoundField DataField="P3" HeaderText="P3" />
                        <asp:BoundField DataField="Saved" HeaderText="Saved" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </section>

    <%-- ===== 2. Leaderboard (Climb the standings) ===== --%>
    <section class="section" id="standings">
        <div class="card">
            <span class="card-num">02</span>
            <h2>Climb the standings</h2>
            <p class="muted">Live league table from the Fantasy League service. Your row is highlighted.</p>

            <div class="table-wrap">
                <asp:Repeater ID="rptBoard" runat="server">
                    <HeaderTemplate>
                        <table class="board">
                            <tr><th>Pos</th><th>Player</th><th>Points</th><th>Exact picks</th></tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr class='<%# (bool)Eval("IsMe") ? "me" : "" %>'>
                            <td><%# Eval("Pos") %></td>
                            <td><%# HttpUtility.HtmlEncode((string)Eval("Player")) %></td>
                            <td><%# Eval("Points") %></td>
                            <td><%# Eval("Exact") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
            </div>
            <asp:Label ID="lblBoard" runat="server" CssClass="muted" />
            <div style="margin-top:12px;">
                <asp:Button ID="btnRefreshBoard" runat="server" Text="Refresh standings" CssClass="btn btn-sm"
                    OnClick="btnRefreshBoard_Click" CausesValidation="false" />
            </div>
        </div>
    </section>

    <%-- ===== 3. My account ===== --%>
    <section class="section" id="account">
        <div class="grid-2">
            <div class="card">
                <span class="card-num">03</span>
                <h2>My account</h2>
                <p><span class="field-label">Username</span><br /><asp:Literal ID="litAccountUser" runat="server" /></p>
                <p><span class="field-label">Member since</span><br /><asp:Literal ID="litSince" runat="server" /></p>
                <p><span class="field-label">Favorite driver / team (from your preferences cookie)</span><br />
                    <asp:Literal ID="litPrefs" runat="server" /></p>
                <a href="LocalComponent.aspx#prefs" class="link-arrow">Edit preferences</a>
            </div>

            <div class="card">
                <h2>Change password</h2>
                <p class="muted">Your new password is encrypted before it is saved to Member.xml.</p>

                <label>Current password</label>
                <asp:TextBox ID="txtOldPass" runat="server" TextMode="Password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtOldPass" ValidationGroup="pw"
                    ErrorMessage="Enter your current password" Display="Dynamic" CssClass="auth-error" />

                <label>New password (6+ characters)</label>
                <asp:TextBox ID="txtNewPass" runat="server" TextMode="Password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewPass" ValidationGroup="pw"
                    ErrorMessage="Enter a new password" Display="Dynamic" CssClass="auth-error" />

                <label>Confirm new password</label>
                <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" />
                <asp:CompareValidator runat="server" ControlToValidate="txtConfirmPass" ControlToCompare="txtNewPass"
                    ValidationGroup="pw" ErrorMessage="Passwords don't match" Display="Dynamic" CssClass="auth-error" />

                <asp:Button ID="btnChangePass" runat="server" Text="Update password" CssClass="btn btn-yellow"
                    OnClick="btnChangePass_Click" ValidationGroup="pw" />
                <asp:Label ID="lblPass" runat="server" CssClass="output" />
            </div>
        </div>
    </section>
</asp:Content>