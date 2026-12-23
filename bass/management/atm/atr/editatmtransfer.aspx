<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editatmtransfer" CodeFile="editatmtransfer.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="AtmInRS" Src="~/UserControls/AtmInRouteSheet.ascx" %>

<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
     <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Transfer History</font> 
                
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Transfer From Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranchfrom" runat="server" CssClass="fr2" AutoPostBack="True"
                    DataValueField="Branchid" DataTextField="BranchName">
                </asp:DropDownList> <a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img id="imgbranchfrom" alt="Add New Branch" src="../../../images/new.gif" runat="server"
                        border="0">
                </a>
                <asp:RangeValidator ID="Rangeddlbranchfrom" runat="server" CssClass="normalTextSmaller"
                    MinimumValue="1" MaximumValue="999999" Display="Dynamic" ErrorMessage="Please Select Transfer Branch From"
                    ControlToValidate="ddlbranchfrom"></asp:RangeValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lblbranch"    Visible=true runat =server  ></asp:Label>    
                    <asp:Label CssClass="normalTextBigBold" ID="lblbranchidfrom"    Visible=false runat =server  ></asp:Label>    
                    
                    </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Transfer To Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbranchto" runat="server" CssClass="fr2" DataValueField="Branchid"
                    DataTextField="BranchName">
                </asp:DropDownList> <a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img id="imgbranchto" alt="Add New Branch" src="../../../images/new.gif" runat="server"
                        border="0">
                </a>
                <asp:RangeValidator ID="Rangeddlbranchto" runat="server" CssClass="normalTextSmaller"
                    MinimumValue="1" MaximumValue="999999" Display="Dynamic" ErrorMessage="Please Select Transfer Branch To"
                    ControlToValidate="ddlbranchto"></asp:RangeValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lbltobranch"    Visible=true runat =server  ></asp:Label>    
                    <asp:Label CssClass="normalTextBigBold" ID="lblbranchidto"    Visible=false runat =server  ></asp:Label>    
                    </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlcustomer" runat="server" CssClass="fr2" AutoPostBack="True"
                    DataValueField="customerid" DataTextField="customername">
                </asp:DropDownList> <a href="javascript:GetUrl('../../branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')">
                    <img id="imgcustomer" runat="server" alt="Add New Customer" src="../../../images/new.gif"
                        border="0">
                </a>
                <asp:RangeValidator ID="rangeddlcust" runat="server" CssClass="normalTextSmaller"
                    MinimumValue="1" MaximumValue="999999" Display="Dynamic" ErrorMessage="Please Select Customer Name"
                    ControlToValidate="ddlcustomer"></asp:RangeValidator>
                     <asp:Label CssClass="normalTextBigBold" ID="lblcustname" Visible=true runat =server  ></asp:Label> 
                    </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Old ATM <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlatm" runat="server" CssClass="fr2" DataTextField="atmnumber"
                    DataValueField="atmid" AutoPostBack="True">
                </asp:DropDownList>
                <asp:RangeValidator ID="Rangeddlatm" runat="server" CssClass="normalTextSmaller"
                    MinimumValue="1" MaximumValue="999999" Display="Dynamic" ErrorMessage="Please Select Old Atm"
                    ControlToValidate="ddlatm"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblatm" Visible=true runat =server ></asp:Label> 
                     <asp:Label CssClass="normalTextBigBold" ID="lblatmno" Visible=false runat =server  ></asp:Label>               
                     <span class="normalTextSmallerBold" ><font  color=purple>View ATM info</font>  </span>&nbsp;
                                     
                <a runat="server" id="acatm" >
                    <img alt="View Atm Information" src="../../../images/icon_detail.gif" border="0"></a>
                </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">New ATM <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtnewatmcode" runat="server" CssClass="fr2" MaxLength="50" ReadOnly="True"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requirednewatmcode" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter New Atm" ControlToValidate="txtnewatmcode"></asp:RequiredFieldValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lblnewatm" Visible=true runat =server  ></asp:Label> 
                    <asp:Label CssClass="normalTextBigBold" ID="lblnewatmnumber"  runat =server  ></asp:Label> 
                    </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Transfer Date <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txttrfdate" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
                <asp:Label CssClass="normalTextBigBold" ID="lbltodate"  runat =server  ></asp:Label> 
                     <span class="normalTextSmallerBold"><font color =red >(dd/mm/yyyy)</font> </span>
                <asp:RequiredFieldValidator ID="Requiredtxttrfdate" runat="server" Display="Dynamic"
                    ErrorMessage="Please enter Transfer Date" ControlToValidate="txttrfdate" CssClass="normalTextSmaller"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="rgtxttrfdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                        ErrorMessage="Please enter proper Transfer date Ex. 01/02/2006" ControlToValidate="txttrfdate"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator></td>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Reason <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlreason" runat="server" CssClass="fr2" DataValueField="reasonid"
                        DataTextField="reason">
                    </asp:DropDownList><a href="javascript:GetUrl('../areason/editatmReason.aspx?flg=3&amp;su=')">
                        <img id="imgreason" alt="Add New Reason" src="../../../images/new.gif" runat="server"
                            border="0">
                    </a>
                    <asp:RangeValidator ID="rangeddlreason" runat="server" CssClass="normalTextSmaller"
                        MinimumValue="1" MaximumValue="99999" Display="Dynamic" ErrorMessage="Please select Reason"
                        ControlToValidate="ddlreason" EnableClientScript="True"></asp:RangeValidator>
                          <asp:Label CssClass="normalTextBigBold" ID="lblatmreason" Visible=true runat =server  ></asp:Label> 
                    <asp:Label CssClass="normalTextBigBold" ID="lblreasonid" Visible=false runat =server  ></asp:Label> 
                        </td>
            </tr>
        <tr>
            <td style="height: 24px" valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td style="height: 24px" valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" Width="320" Rows="4" TextMode="MultiLine"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtAddedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtAddedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left" width="100%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">&nbsp;
                            <input id="lbsubex" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbsubex"
                                runat="server">&nbsp;
                            <input id="lbapprove" accesskey="a" type="submit" value="Approve" name="lbsubmit"
                                runat="server">&nbsp;
                            <input id="lbappex" accesskey="p" type="submit" value="Approve &amp; Exit" name="lbsubex"
                                runat="server">&nbsp;
                            <input id="lbreject" accesskey="r" visible="false" onclick="GetUrl('../atmrej/rejectatm.aspx?flg=3&amp;statusid=5&amp;hidpath=../../atm/atr/atmtransfer.aspx&amp;su=')"
                                type="button" value="Reject" runat="server">&nbsp;
                            <input id="btnclose" accesskey="c" type="button" value="Cancel" runat="server">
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
            <td colspan="2">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label></td>
        </tr>
         <tr>
            <td  width="100%" colspan="2">
          
                <BA:AtmInRS id="AtmNotC" visible=false runat=server EnableViewState =false  />
                <BA:AtmInRS id="AtmC" visible=false runat=server   EnableViewState =false />
            
                
            </td>
        </tr>
    </table>
</asp:Content>
