<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editatmtakenover" CodeFile="editatmtakenover.aspx.vb"  MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Taken Over Approval</font> 
                
</asp:Content>

<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%" style="height: 16px">
                <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span></td>
            <td valign="top" style="height: 16px">
                <asp:DropDownList ID="ddlbank" DataTextField="customername" DataValueField="customerid"
                    runat="server" CssClass="fr2" AutoPostBack="True">
                </asp:DropDownList> 
                    <asp:RangeValidator ID="Rangeddlbank" runat="server" ControlToValidate="ddlbank"
                        CssClass="normalTextSmaller" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Bank Name "
                        Display="Dynamic"></asp:RangeValidator>
                        <asp:Label CssClass="normalTextBigBold" ID="lblcustname" Visible=true runat =server  ></asp:Label> 
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                    DataValueField="branchid" AutoPostBack="True">
                </asp:DropDownList>
                    <asp:RangeValidator ID="rangeddlbranch" runat="server" ControlToValidate="ddlbranch"
                        CssClass="normalTextSmaller" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Branch name"
                        Display="Dynamic"></asp:RangeValidator>
                     <asp:Label CssClass="normalTextBigBold" ID="lblbranch"    Visible=true runat =server  ></asp:Label>    
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
            
                <span class="normalTextSmallerBold">ATM <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmnumber" runat="server" CssClass="fr2" DataTextField="atmnumber"
                    DataValueField="atmid">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvddlatmnumber" runat=server ControlToValidate="ddlatmnumber"
                    CssClass="normalTextSmaller" ErrorMessage="Please Select ATM Number" Display="Dynamic"></asp:RequiredFieldValidator>
                <asp:RangeValidator ID="Rangeddlatmnumber" runat="server" ControlToValidate="ddlatmnumber"
                    CssClass="normalTextSmaller" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select ATM Number"
                    Display="Dynamic"></asp:RangeValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lblatm" Visible=true runat =server  ></asp:Label> 
                     <asp:Label CssClass="normalTextBigBold" ID="lblatmno" Visible=false runat =server  ></asp:Label>&nbsp;
                
                 <span class="normalTextSmallerBold" ><font  color=purple>View ATM info</font>  </span>
                <a runat="server" id="acatm" >
                    <img alt="View Atm Information" src="../../../images/icon_detail.gif" border="0"></a>
                 <span class="normalTextSmallerBold"><font color=purple >Edit Atm</font>  </span>        
                <a runat="server" id="acatmedit">
                    <img alt="Edit Atm Information" src="../../../images/icon-pencil.gif" border="0"></a>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Taken Over Date"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstatusdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label CssClass="normalTextBigBold" ID="lbltodate" Visible=true runat =server  ></asp:Label> 
                <span class="normalTextSmallerBold"><font color="red">(dd/mm/yyyy)</font> </span>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" ControlToValidate="txtstatusdate"
                    CssClass="normalTextSmaller" ErrorMessage="Please enter ATM Taken Over Date"
                    Display="Dynamic"></asp:RequiredFieldValidator>
                    
                <asp:RegularExpressionValidator ID="rgtxtstatusdate" runat="server" CssClass="normalTextSmaller"
                    ControlToValidate="txtstatusdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                    ErrorMessage="Please enter proper ATM Taken Over date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator>
                    
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Atm Reason <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmreason" runat="server" CssClass="fr2" DataTextField="reason"
                    DataValueField="reasonid">
                </asp:DropDownList>
                <asp:RangeValidator ID="rangeatmreason" runat="server" ControlToValidate="ddlatmreason"
                    CssClass="normalTextSmaller" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select ATM Reason "
                    Display="Dynamic"></asp:RangeValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lblatmreason" Visible=true runat =server  ></asp:Label> 
                    <asp:Label CssClass="normalTextBigBold" ID="lblreasonid" Visible=false runat =server  ></asp:Label> 
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" Rows='4'
                    Width='320' TextMode="MultiLine"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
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
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="20%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="s">&nbsp;
                            <input id="lbsubmite" type="submit" value="Submit &amp; Exit" name="lbsubmite" runat="server"
                                accesskey="e">&nbsp;
                            <input id="lbapprove" type="submit" value="Approve" name="lbapprove" runat="server"
                                accesskey="a">&nbsp;
                            <input type="submit" id="lbapex" accesskey="p" value="Approve &amp; Exit" runat="server"
                                name="lbapex">&nbsp;
                            <input id="lbreject" runat="server" onclick="GetUrl('../atmrej/rejectatm.aspx?flg=3&amp;statusid=3&amp;hidpath=../../atm/ato/atmtakenover.aspx&amp;su=')"
                                type="button" value="Reject" accesskey="r">&nbsp;
                            <input id="btnclose" type="button" value="Cancel" runat="server" accesskey="c"></td>
                        <td>
                            &nbsp;</td>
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
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
