<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="CdpStopDetails.aspx.vb" Inherits="REPORTS_CdpStopDetails" %>  
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Stops
                Detail Report&nbsp;</font>         
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <asp:Timer ID="Timer1" runat="server" Interval="100" ></asp:Timer>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">    
        <ContentTemplate>
            <div style="height: 500px">
                <table width="100%">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lbltitle" runat="server">Stops Detail Report</asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="189">
                            <span class="normalTextSmallerBold">Branch:</span>
                        </td>
                        <td valign="top" colspan="">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div style="height: 200; overflow: auto; border: solid 1px Black; border-color: Black">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                                RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                                AutoPostBack="true" RepeatColumns="4">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true"
                                            ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                            Text="Select All" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <%--<td>
                <asp:DropDownList ID="ddlBranch" runat="server" AutoPostBack="true">
                </asp:DropDownList>
            </td>--%>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="189">
                            <span class="normalTextSmallerBold">Billing Customer:</span>
                        </td>
                        <%-- <td bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlBilltocustomer" runat="server" AutoPostBack="true">
                </asp:DropDownList>
            </td>--%>
                        <td valign="top" bgcolor="#eeeeee">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div style="height: 170; overflow: auto; border: solid 1px Black; border-color: Black">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbillcust"
                                                RepeatDirection="Horizontal" AutoPostBack="true" DataValueField="billtocustomerid"
                                                DataTextField="billtocustomer" RepeatColumns="4">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chkallBilltocust"
                                            AutoPostBack="true" onClick="javascript:SelectAll(this.checked,this.id,'chkbillcust');"
                                            Text="Select All" />
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="189">
                            <span class="normalTextSmallerBold">Customer:</span>
                        </td>
                        <%--<td>
                <asp:DropDownList ID="ddlCustomer" runat="server">
                </asp:DropDownList>
            </td>--%>
                        <td valign="top">
                            <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="85%">
                                        <div style="height: 170; overflow: auto; border: solid 1px Black; border-color: Black">
                                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                                                DataValueField="customerid" DataTextField="customername" RepeatColumns="4">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                    <td align="right" valign="top">
                                        <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                                            Text="Select All" />
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="189">
                            <span class="normalTextSmallerBold">Status:</span>
                        </td>
                        <td bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlStatus" runat="server">
                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="46"></asp:ListItem>
                                <asp:ListItem Text="In Active" Value="47"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Button ID="btnShow" runat="server" Text="Show" Width="100px" />
                            <asp:Button ID="btnExit" runat="server" Text="Exit" Width="100px" CausesValidation="false" />
                        </td>
                    </tr>
                </table>
            </div>             
        </ContentTemplate>
          <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
            </Triggers>
    </asp:UpdatePanel>
</asp:Content>
