<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.stopdtlaccessories"
    CodeFile="stopdtlaccessories.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine/Stop
                &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Accessories.&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Assign Stop Acc. </font> 
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

    <script language="javascript">
<!--
function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cblatm') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One Stop ID')
					return false;
					
				}
					else
				{
					return true;
				}
				}
//-->
    </script>
    <table class="tan-border" cellspacing="0" cellpadding="1" width="100%" border="0">
        <tr>
            <td valign="top" width="70%">
                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                            <asp:Label ID="Label1" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
                        <td valign="top" colspan="2">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" AutoPostBack="True"
                                DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>&nbsp;&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/branch/editbranch.aspx?flg=3&amp;su=')">
                                <img alt="Add New Branch" src="../../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="Rangevalidator1" ControlToValidate="ddlbranch" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Branch Name"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Customer </span>
                        </td>
                        <td valign="top" bgcolor="#eeeeee" colspan="2">
                            <asp:DropDownList ID="ddlcustomer" AutoPostBack="True" runat="server" CssClass="fr2"
                                DataTextField="customername" DataValueField="customerid">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')">
                                <img alt="Add New Customer" src="../../../images/new.gif" border="0"></a>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Accessories <font color="red"><b>*</b></font></span>
                        </td>
                        <td colspan="2">
                            <asp:DropDownList runat="server" AutoPostBack="True" ID="ddlaccessories" DataValueField="accessoriesid"
                                DataTextField="name">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Stop Name <font color="red"><b>*</b></font></span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:CheckBoxList runat="server" ID="cblatm" DataTextField="stopdesc" CssClass="normaltextsmaller"
                                DataValueField="stopid" RepeatColumns="2" RepeatDirection="Horizontal">
                            </asp:CheckBoxList>
                        </td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:CheckBox ID="cbremoveall" runat="server" Text='Select All' CssClass="normaltextsmallerbold"
                                OnClick="javascript: return SelectAll(this.checked, this.id,'cblatm');"></asp:CheckBox></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblmodifiedby" runat="server">Remove By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td valign="top" colspan="2">
                            <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblmodifiedon" runat="server">Remove On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td valign="top" colspan="2" bgcolor="#eeeeee">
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
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;</td>
                        <td valign="top" align="right" width="8%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSubex" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server"></td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" accesskey="c" runat="server" type="button" value="Cancel" name="btnclose">
                        </td>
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
            <td align="center" colspan="2" width="100%">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
