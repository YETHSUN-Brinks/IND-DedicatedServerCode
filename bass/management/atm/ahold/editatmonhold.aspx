<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editatmonhold" CodeFile="editatmonhold.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<%@ Register TagPrefix="BA" TagName="AtmInRS" Src="~/UserControls/AtmInRouteSheet.ascx" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Temp Susp/Hold</font> 
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
                <td valign="top">
                    <asp:DropDownList ID="company" AutoPostBack="true" DataTextField="BranchName" DataValueField="Branchid"  CssClass="fr2" runat=server ></asp:DropDownList>
                    
                    <asp:RangeValidator ID="Rangevalidator1" runat="server" Display="Dynamic" ErrorMessage="Please select branch name"
                        ControlToValidate="company" MinimumValue="1" MaximumValue="9999999" CssClass="normalTextSmaller"></asp:RangeValidator>
                         <asp:Label CssClass="normalTextBigBold" ID="lblbranch"    Visible=true runat =server  ></asp:Label>    
                        </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlcustomer" AutoPostBack="True" runat="server" CssClass="fr2"
                        DataTextField="customername" DataValueField="customerid">
                    </asp:DropDownList><a href="javascript:GetUrl('../../branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')"><img
                        alt="Add New Customer" runat="server" id="imgcustomer" src="../../../images/new.gif"
                        border="0"></a>
                    <asp:RangeValidator ID="Rngddlcustomer" runat="server" Display="Dynamic" ErrorMessage="Please select Customer name"
                        ControlToValidate="ddlcustomer" MinimumValue="1" MaximumValue="9999999" CssClass="normalTextSmaller"></asp:RangeValidator>
                        <asp:Label CssClass="normalTextBigBold" ID="lblcustname" Visible=true runat =server  ></asp:Label> 
                        </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">ATM <font color="red"><b>*</b></font></span></td>
                <td valign="top">
                    <asp:DropDownList ID="ddlatm" runat="server" CssClass="fr2"  DataTextField="atmnumber"
                        DataValueField="atmid">
                    </asp:DropDownList><asp:RangeValidator ID="Rngonholddate" runat="server" Display="Dynamic"
                        CssClass="normalTextSmaller" ErrorMessage="Please select Atm" ControlToValidate="ddlatm"
                        MinimumValue="1" MaximumValue="9999999"></asp:RangeValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lblatm" Visible=true runat =server  ></asp:Label> 
                     <asp:Label CssClass="normalTextBigBold" ID="lblatmno" Visible=false runat =server  ></asp:Label>               
                     <span class="normalTextSmallerBold" ><font  color=purple>View ATM info</font>  </span>&nbsp;
                                     
                <a runat="server" id="acatm" >
                    <img alt="View Atm Information" src="../../../images/icon_detail.gif" border="0"></a>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <asp:Label ID="lblonholddate" runat="server" CssClass="normalTextSmallerBold" Text="On Hold Date"></asp:Label><span
                        class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtonholddate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                    <asp:Label CssClass="normalTextBigBold" ID="lbltodate" Visible=false runat =server  ></asp:Label> 
                     <span class="normalTextSmallerBold"><font color =red >(dd/mm/yyyy)</font> </span>
                    <asp:RequiredFieldValidator ID="rfvcallclass" runat="server" ControlToValidate="txtonholddate"
                        CssClass="normalTextSmaller" ErrorMessage="Please enter atm on hold date" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                            ID="revedt" runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtonholddate"
                            ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                            ErrorMessage="Please enter proper end date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">ATM Reason<font color="red"> <b>*</b></font></span></td>
                <td valign="top">
                    <asp:DropDownList ID="Ddlatmreason" runat="server" CssClass="fr2" DataTextField="reason"
                        DataValueField="reasonid">
                    </asp:DropDownList>
                    <a href="javascript:GetUrl('../areason/editatmReason.aspx?flg=3&amp;su=')">
                        <img alt="Add New AtmReason" src="../../../images/new.gif" id="imgatm" runat="server"
                            border="0"></a>
                    <asp:RangeValidator ID="Rngatmreason" runat="server" Display="Dynamic" CssClass="normalTextSmaller"
                        ErrorMessage="Please select Atm Reason" ControlToValidate="Ddlatmreason" MinimumValue="1"
                        MaximumValue="9999999"></asp:RangeValidator>
                         <asp:Label CssClass="normalTextBigBold" ID="lblatmreason" Visible=true runat =server  ></asp:Label> 
                    <asp:Label CssClass="normalTextBigBold" ID="lblreasonid" Visible=false runat =server  ></asp:Label> 
                        </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Remarks</span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtremarks" runat="server" MaxLength="400" CssClass="fr2" Rows="4"
                        TextMode="MultiLine" Width="320"></asp:TextBox></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top">
                    <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                        DisplayMode="BulletList"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0" align="center">
                        <tr>
                            <td width="100%" align="center">
                                <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                    accesskey="s">
                                <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                    accesskey="e">
                                <input id="lbap" runat="server" type="submit" accesskey="a" value="Approve">
                                <input id="lbapex" runat="server" type="submit" accesskey="p" value="Approve & Exit">
                                <input id="lbreject" onclick="GetUrl('../atmrej/rejectatm.aspx?flg=3&amp;statusid=6&amp;hidpath=../../atm/ahold/atmonhold.aspx&amp;su=')"
                                    type="button" value="Reject" accesskey="r" runat="server">
                                <input id="btnclose" type="button" runat="server" value="Cancel" accesskey="c">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="normalTextSmaller" align="center" colspan="2">
                    <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
            </tr>
        <tr>
            <td width="100%" colspan="2">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td  width="100%" colspan="2">
          
                <BA:AtmInRS id="AtmNotC" visible=false runat=server  EnableViewState =false />
                <BA:AtmInRS id="AtmC" visible=false runat=server EnableViewState =false  />
            
                
            </td>
        </tr>
    </table>
</asp:Content>
