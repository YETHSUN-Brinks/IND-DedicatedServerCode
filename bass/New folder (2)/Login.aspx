<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Login" CodeFile="Login.aspx.vb" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
    <title>Login</title>
    <meta content="Microsoft Visual Studio.NET 7.0" name="GENERATOR">
    <meta content="Visual Basic 7.0" name="CODE_LANGUAGE">
    <meta content="JavaScript" name="vs_defaultClientScript">
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
    <link href="<%=Application("APPLICATION_PATH")%>/css/styles.css" type="text/css" rel="stylesheet">
</head>
<body leftmargin="0" topmargin="0" rightmargin="0">
    <form id="frmlogin" method="post" runat="server">
        <table height="447" cellspacing="0" cellpadding="0" width="100%" border="0">
            <tbody>
                <tr>
                    <td width="100%" colspan="2" align="left" valign="top" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                        height="58">
                        <asp:Label runat="server" ID="lblheader"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td bgcolor="#0066cc" colspan="2" height="1">
                        <img height="1" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0"></td>
                </tr>
                <tr>
                    <td valign="top" width="100%" bgcolor="#8caee1" colspan="2" height="1">
                        <table cellspacing="0" cellpadding="0" width="100%" border="0">
                            <tr>
                                <td valign="middle" align="right" width="50%">
                                    <font face="arial" size="2"><b>
                                        <asp:Label runat="server" ID="lblserver" Visible="false"></asp:Label></b></font></td>
                                <td align="right" width="50%">
                                    <font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td bgcolor="#0066cc" colspan="2" height="1">
                        <img height="1" src="images/0x0.gif" border="0"></td>
                </tr>
                <tr>
                    <td width="354" colspan="2">
                        <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></td>
                </tr>
                <tr>
                    <td valign="top" align="center" colspan="2">
                        <table cellspacing="0" cellpadding="1" width="390" bgcolor="#eeeeee" border="0">
                            <tbody>
                                <tr>
                                    <td align="center" bgcolor="#8caee1">
                                        <table height="1" cellspacing="0" cellpadding="1" width="100%" align="center" border="0">
                                            <tr>
                                                <td style="height: 17px">
                                                    <font face="arial" size="2"><b>Sign On</b></font></td>
                                            </tr>
                                            <tr>
                                                <td align="center" bgcolor="#ffffff">
                                                    <table cellspacing="0" cellpadding="0" width="356" align="center" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td class="logo" align="center" width="354" colspan="2"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="logo" align="center" width="354" colspan="2"></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2">&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="logo" align="center" width="354" colspan="2">Sign On</td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2">&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="liHead" align="center" width="354" colspan="2"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="litxt" valign="top" nowrap align="right" width="163" style="height: 21px">
                                                                    <b>User Name:</b></td>
                                                                <td width="189" style="height: 21px">
                                                                    <input class="fr2" id="txtUserid" type="text" maxlength="30" runat="server" name="txtUserid">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="354" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="litxt" valign="top" align="right" width="163">
                                                                    <b>Password:</b>
                                                                </td>
                                                                <td width="189">
                                                                    <input class="fr2" id="txtPassword" type="password" runat="server" name="txtPassword">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="354" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif"
                                                                        width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="354" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif"
                                                                        width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="163">&nbsp;</td>
                                                                <td width="189">
                                                                    <input type="submit" id="lblogin" value="Sign In" runat="server">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2"></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2"></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="100%" colspan="2">
                                                                    <asp:Panel ID="pnlerr" runat="server">
                                                                        <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                            <tr>
                                                                                <td valign="top" align="left">
                                                                                    <font face="tahoma" color="#ff3300" size="2">
                                                                                        <asp:Label ID="lblerrmessage" runat="server"></asp:Label></font></td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>

                                                   



                                                </td>
                                            </tr>
                                        </table>

                                         
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
				
				
				 
				
				
			<tr><td></td></tr>
			<tr>
                    <td align="center">
                        <asp:Label ID="lblmaintanenceAlert" Font-Bold="true"  ForeColor="Red" Font-Size="14px" Text="" runat="server" />
                    </td>
            </tr>
			<tr>
                    <td align="center">
                        <asp:HyperLink ID="lblUrl"  Font-Size="14px" runat="server"></asp:HyperLink>
                    </td>
            </tr>
			
			
			<tr><td></td></tr>
			<tr><td></td></tr>
			<tr><td></td></tr>
			<tr><td></td></tr>
			<tr><td></td></tr>
			<tr><td></td></tr>
			<tr><td></td></tr>
                <tr>
				
                    <td align="center" width="100%" colspan="2">
                        <asp:Panel ID="Panel1" runat="server" HorizontalAlign="Center">
                            <%--<h5><u><b><label id="lblinfo"  > IT Support Employee Details</label></b></u> </h5>--%>
                            <%--<u><b> <asp:Label ID="lblinfo" runat="server" Text="IT Support Employee Details"></asp:Label></b></u></td>--%>
                            <asp:Label Font-Bold="true" Font-Underline="true" ForeColor="Black" runat="server" ID="lblinfo" Text="IT Support Employee Details"></asp:Label>

                            <div style="margin-left:1%; margin-bottom:10%">
                               
                                                        <table cellspacing="0" cellpadding="10" width="100%" border="0" >
                                                            
                                                            <tr align="center">
                                                                 <asp:GridView ID="GridView2" runat="server"   RowStyle-BorderWidth="1" 
                                                                      AutoGenerateColumns="False" HorizontalAlign="Center" CellPadding="4" ForeColor="#333333">

<%--                                                                      <asp:GridView ID="dgCaseDetails" runat="server" AutoGenerateColumns="false" Visible="false"
                                                        EmptyDataText="No records has been added." Width="610px" OnRowDataBound="dgCaseDetails_RowDataBound">--%>
                                                        <AlternatingRowStyle CssClass ="grid-alternate-item" BackColor="White" />  
            <Columns>
                <asp:BoundField DataField="shiftname" HeaderText="Shift Name" SortExpression="shiftname" />
                <asp:BoundField DataField="shifttiming" HeaderText="Timing" SortExpression="shifttiming" />
                <asp:BoundField DataField="personname" HeaderText="Name" SortExpression="personname" />
                <asp:BoundField DataField="mobileno" HeaderText="Contact No" SortExpression="mobileno" />
                <asp:BoundField DataField="lanlineno" HeaderText="Landline" SortExpression="lanlineno" />
                <asp:BoundField DataField="emailid" HeaderText="Email" SortExpression="emailid" />
            </Columns>
                                                                     <EditRowStyle BackColor="#2461BF" />
                                                                     <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                     <HeaderStyle BackColor="LightBlue" Font-Bold="True" ForeColor="White" />
                                                                     <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                     <RowStyle BackColor="#EFF3FB" />
                                                                     <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                     <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                     <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                     <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                     <SortedDescendingHeaderStyle BackColor="#4870BE" />
        </asp:GridView>
       
                                                            </tr>
                                                        </table>
                                </div>
								
								  <div style="text-align: center;">
                                 
             
                                  <asp:Label ID="Label3" Font-Bold="true"  ForeColor="Black" Font-Size="14px" Text="Maintenance Activity Alert :" runat="server" />
                                 <br><br>
                                 <asp:Label ID="Label1" Font-Bold="true"  ForeColor="Red" Font-Size="14px" Text="Today at 08:30 PM to 10:00 PM, due to server maintenance activity eRouting application will be not accessible for 10.195.20.20 server. " runat="server" />
            
                <br><br>
            <asp:Label ID="Label2" Font-Bold="true"  ForeColor="Red" Font-Size="14px" Text="During this period you may access alternate url for eRouting i.e " runat="server" />
            
         <asp:HyperLink NavigateUrl="https://brinksindia.com/bass/login.aspx" BorderColor="Green"

             BorderWidth="2"
             ForeColor="Blue" runat="server">https://brinksindia.com/bass/login.aspx </asp:HyperLink>
                                      <a href="<%= Page.ResolveUrl("https://brinksindia.com/bass/login.aspx")%>">Click Here</a>
        </div>
		
		
                                                    </asp:Panel>
                    </td>

                </tr>
                
            </tbody>

        </table>
       
    </form>
</body>
</html>
