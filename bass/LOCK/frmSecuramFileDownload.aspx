<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="frmSecuramFileDownload.aspx.vb" Inherits="LOCK_frmSecuramFileDownload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Lock&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"></font>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">

        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%"  style="height:400px;" border="0">
                     <tr>
                        <td valign="top" align="left" width="15%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Generate Report"
                                name="lbsubmit" runat="server">
                        </td>
                    </tr>
                    <tr>
                       
                        <td valign="top" align="center" width="100%">
                            <asp:GridView ID="grvExcelData" runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
                                Font-Size="X-Small" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="True"
                                BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff"
                                AutoGenerateColumns="true">
                                <HeaderStyle Font-Bold="True" CssClass="grid-header" Font-Size="X-Small" Width="100px"></HeaderStyle>
                                <AlternatingRowStyle CssClass="grid-alternate-item" Font-Size="X-Small" Width="100px"
                                    Wrap="true" />
                                <Columns>
                                </Columns>
                            </asp:GridView>
                        </td>
                        
                    </tr>
                  <tr>
                        <td valign="top" align="left" width="15%"> 
                            
                          <div id="divCd" visible="false" Font-Names="arial" Font-Size="Smaller"  runat="server"> Confirm to download:</div>
                            
                        <asp:ImageButton Height="30px" Width="30px" ImageUrl="~/Images/Excel.png" ID="btnExport" Visible="false" runat="server" Text="" OnClick="ExportToExcel" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
                are required fields
										<asp:Label ID="lblquery" runat="server" Visible="False"></asp:Label></span>&nbsp;
									<asp:Label ID="lblmsg" runat="server" Font-Bold="True" ForeColor="#ff0033"></asp:Label>&nbsp;
									<input id="checkprocess" runat="server" type="hidden">
            </td>
        </tr>

    </table>
</asp:Content>

