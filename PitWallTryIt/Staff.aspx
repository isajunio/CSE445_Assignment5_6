<%@ Page Title="Staff | Pit Wall" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="PitWallTryIt.Staff" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%-- Staff page (Assignment 6). By: Ayomide Oshilaja. --%>

    <section class="hero">
        <div class="eyebrow yellow">Staff only · Race control</div>
        <h1>Race control, <span class="accent"><asp:Literal ID="litStaff" runat="server" />.</span></h1>
        <p class="lead">Watch the site, manage members, score races and add staff accounts.</p>
    </section>

    <%-- ===== 1. Site stats ===== --%>
    <section class="section" id="stats">
        <div class="grid-3">
            <div class="card">
                <span class="card-num">01</span>
                <h3>Visitors since app start</h3>
                <h2><asp:Literal ID="litVisitors" runat="server" /></h2>
                <p class="muted">Application state, counted in Global.asax Session_Start.</p>
            </div>
            <div class="card">
                <h3>Members</h3>
                <h2><asp:Literal ID="litMemberCount" runat="server" /></h2>
                <p class="muted">Accounts in Member.xml.</p>
            </div>
            <div class="card">
                <h3>Saved picks</h3>
                <h2><asp:Literal ID="litPickCount" runat="server" /></h2>
                <p class="muted">All member picks in Member.xml.</p>
            </div>
        </div>
        <div class="card">
            <h3>Last application error</h3>
            <asp:Label ID="lblLastError" runat="server" CssClass="output" />
        </div>
    </section>

    <%-- ===== 2. Manage members ===== --%>
    <section class="section" id="members">
        <div class="card">
            <span class="card-num">02</span>
            <h2>Manage members</h2>
            <p class="muted">Every member in Member.xml. Remove deletes the account and its picks.</p>

            <div class="table-wrap">
                <asp:GridView ID="gvMembers" runat="server" AutoGenerateColumns="false" CssClass="board"
                    GridLines="None" EmptyDataText="No members yet." OnRowCommand="gvMembers_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Username" HeaderText="Username" HtmlEncode="true" />
                        <asp:BoundField DataField="Created" HeaderText="Member since" />
                        <asp:BoundField DataField="PickCount" HeaderText="Picks" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" Text="Remove" CommandName="RemoveMember"
                                    CommandArgument='<%# Eval("Username") %>' CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <asp:Label ID="lblMembers" runat="server" CssClass="output" />

            <h3 style="margin-top:22px;">Reset a member's password</h3>
            <div class="form-row">
                <div>
                    <label>Username</label>
                    <asp:TextBox ID="txtResetUser" runat="server" />
                </div>
                <div>
                    <label>New password (6+ characters)</label>
                    <asp:TextBox ID="txtResetPass" runat="server" TextMode="Password" />
                </div>
                <div>
                    <asp:Button ID="btnResetPass" runat="server" Text="Reset password" CssClass="btn btn-yellow"
                        OnClick="btnResetPass_Click" CausesValidation="false" />
                </div>
            </div>
            <asp:Label ID="lblReset" runat="server" CssClass="output" />
        </div>
    </section>

    <%-- ===== 3. Score a race ===== --%>
    <section class="section" id="score">
        <div class="card">
            <span class="card-num">03</span>
            <h2>Score a race</h2>
            <p class="muted">Calls ScoreRace on the Fantasy League service, then reloads the standings.</p>

            <div class="form-row">
                <div>
                    <label>Race session key (9693 = Australia 2025)</label>
                    <asp:TextBox ID="txtScoreRace" runat="server" Text="9693" MaxLength="6" />
                </div>
                <div>
                    <asp:Button ID="btnScore" runat="server" Text="Score race" CssClass="btn btn-yellow"
                        OnClick="btnScore_Click" CausesValidation="false" />
                </div>
            </div>
            <asp:Label ID="lblScore" runat="server" CssClass="output" />

            <h3 style="margin-top:22px;">Current standings</h3>
            <asp:Label ID="lblBoard" runat="server" CssClass="output" />
        </div>
    </section>

    <%-- ===== 4. Add staff account ===== --%>
    <section class="section" id="addstaff">
        <div class="card">
            <span class="card-num">04</span>
            <h2>Add a staff account</h2>
            <p class="muted">Saved to Staff.xml. The password is hashed (SHA-256 with a random salt) using the team DLL.</p>

            <div class="form-row">
                <div>
                    <label>Username (3 to 20 letters, numbers or _)</label>
                    <asp:TextBox ID="txtNewStaff" runat="server" />
                </div>
                <div>
                    <label>Password (6+ characters)</label>
                    <asp:TextBox ID="txtNewStaffPass" runat="server" TextMode="Password" />
                </div>
                <div>
                    <asp:Button ID="btnAddStaff" runat="server" Text="Add staff" CssClass="btn btn-yellow"
                        OnClick="btnAddStaff_Click" CausesValidation="false" />
                </div>
            </div>
            <asp:Label ID="lblAddStaff" runat="server" CssClass="output" />
        </div>
    </section>
</asp:Content>