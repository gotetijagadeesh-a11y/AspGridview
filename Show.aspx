<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Show.aspx.cs" Inherits="AspGridview.Show" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <asp:GridView ID="grid1" runat="server" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="jagguid" />
                        <asp:BoundField DataField="Name" HeaderText="name" />
                        <asp:BoundField DataField="password" HeaderText="password" />
                        <asp:BoundField DataField="email" HeaderText="email" />
                        <asp:BoundField DataField="address" HeaderText="address" />
                        <asp:BoundField DataField="pincode" HeaderText="pincode" />
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Text="Edit" NavigateUrl='<%"page.aspx?id="+Eval("id) %>' ></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </center>
        </div>
    </form>
</body>
</html>
