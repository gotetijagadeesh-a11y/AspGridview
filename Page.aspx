<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Page.aspx.cs" Inherits="AspGridview.Page" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ceter>
                <asp:HiddenField ID="hide1" runat="server" />
                <table>
                    <tr>
                        <td>
                            Name:
                        </td>
                        <td>
                            <asp:TextBox ID="txtname" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Password:</td>
                        <td>
                            <asp:TextBox ID="txtpass" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Email:</td>
                        <td>
                            <asp:TextBox ID="txtemail" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td> Address:</td>
                        <td>
                            <asp:TextBox ID="txtadress" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Pincode:</td>
                        <td>
                            <asp:TextBox ID="txtpincode" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <asp:Button ID="btnreg" runat="server" text="Register" OnClick="btnreg_Click" /><br />
                <asp:Label ID="labdis" runat="server"></asp:Label>
            </ceter>
        </div>
    </form>
</body>
</html>
