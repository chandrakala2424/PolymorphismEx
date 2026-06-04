<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PolymorphismEx.Login" %>

<form runat="server">

Enter Username

<asp:TextBox ID="txtUser" runat="server"></asp:TextBox>

<br /><br />

Select Role

<asp:DropDownList ID="ddlRole" runat="server">
    <asp:ListItem>Admin</asp:ListItem>
    <asp:ListItem>Employee</asp:ListItem>
</asp:DropDownList>

<br /><br />

<asp:Button ID="btnLogin"
runat="server"
Text="Login"
OnClick="btnLogin_Click"/>

</form>