<%@ Page Language="VB" AutoEventWireup="false" CodeFile="editfeederbranchname.aspx.vb"
    Inherits="BASS.management_feeder_editfeederbranch" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Branch<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Location<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0">&nbsp;Edit </font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Feeder branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtfeederbranchname" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator1" runat="server" Display="Dynamic" ErrorMessage="Please Enter Feeder branch"
                    ControlToValidate="txtfeederbranchname" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
            </td>
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Feeder Branch Code </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtfeederbranchcode" runat="server" CssClass="fr2" MaxLength="25"></asp:TextBox>                
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Billing Customer <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlbillingcust" runat="server" CssClass="fr4" DataTextField="billtocustomer"
                    DataValueField="billtocustomerid" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="rqvddlbillingcust" Display="Dynamic" runat="server" Type="Integer"
                    ControlToValidate="ddlbillingcust" MinimumValue="1" MaximumValue="99999" CssClass="normalTextSmaller"
                    ErrorMessage="Please Select Billing Customer"></asp:RangeValidator>
                &nbsp;<a href="javascript:GetUrl('../cit/BILL/editbilltocustomer.aspx?flg=3&amp;su=')"><img
                    alt="Add New Billing Customer" src="../../Images/new.gif" border="0">
                </a>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlcustomer" runat="server" CssClass="fr2" DataTextField="customername"
                    DataValueField="customerid">
                    <asp:ListItem>--Select--</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="rqvddlcustomer" Display="Dynamic" runat="server" ControlToValidate="ddlcustomer"
                    MinimumValue="1" MaximumValue="999999" CssClass="normalTextSmaller" ErrorMessage="Please Select Customer"></asp:RangeValidator>
                &nbsp;<a href="javascript:GetUrl('../cust/cust/editcustomer.aspx?flg=3&amp;su=')"><img
                    alt="Add New Customer" src="../../Images/new.gif" border="0"></a>
                <%--<asp:requiredfieldvalidator id="Requiredfieldvalidator3" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Customer " ControlToValidate="ddlcustomer"></asp:requiredfieldvalidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch name <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" DataValueField="branchid">
                </asp:DropDownList>
                <asp:RangeValidator ID="rqvddlbranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please Select Branch "
                    ControlToValidate="ddlbranch"></asp:RangeValidator>
                &nbsp;<a href="javascript:GetUrl('../branch/branch/editbranch.aspx?flg=3&amp;su=')"><img
                    alt="Add New Customer" src="../../Images/new.gif" border="0"></a>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Account no. </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtAccno" runat="server" CssClass="fr2" MaxLength="30" Width="150"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Sponser Bank Name </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtsponserbank" runat="server" CssClass="fr2" MaxLength="100" Width="200"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtremarks" runat="server" TextMode="MultiLine" CssClass="fr2" MaxLength="250"
                    Width="300"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="2" >
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="8%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="s">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                accesskey="e">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" name="btnclose" type="button" value="Cancel" accesskey="c" runat="server">
                            <td>
                                &nbsp;
                            </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
            </td>
        </tr>
         
           <tr>
                                  <td colspan="2"  >
                                       <div runat="server" id="atmdiv" visible="false"  style="height:200px;overflow:auto;margin-left:10px "  >
                      <span class="normalTextSmaller"><font color="red"><b>Note :-</b></font>
							This Fedder Branch is assigned to bellow Atms.You can not change billtocustomer,customer,Branch.</span>
                         
                            <asp:GridView ID="GridViewAtm" runat="server"   CssClass="normalTextSmaller"   AutoGenerateColumns="false">
                            <HeaderStyle  CssClass="grid-header"  Font-Bold="true" />
                          
                            <Columns>
                            <asp:BoundField HeaderText="Branch" DataField="branchname"   >
                               <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Brinks Atm Number" DataField="atmnumber"  >
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Cust Atm Number" DataField="custatmnumber"  > 
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:BoundField>                        
                            </Columns>
                         
                            </asp:GridView>
                       </div>
                                 </td>	
                              </tr>	
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>&nbsp; Submit : <b>
                    ALT+S ;</b></span>&nbsp;<span class="normalTextsmaller"> Submit and Exit : <b>ALT+E
                        ;</b></span>&nbsp;<span class="normalTextsmaller">Cancel : <b>ALT+C</b></span>
            </td>
        </tr>
    </table>
</asp:Content>
