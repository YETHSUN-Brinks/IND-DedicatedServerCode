<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.removeatm" CodeFile="removeatm.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Master Run<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Remove Machine</font> 
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
<!--
	function checkcblist()
{

var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cblrun') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					}
					
				if (vCount==0)
				{	
					alert('Please Select atleast One Run NO')
					return false;
				}
					else
				{
					return true;
				}
				}
       //var manish
     
//		var c1 = 0;
//		
//	   var tableBody = document.getElementById(cblist).childNodes[0]; 
//	   var test1 = document.getElementById(cblist).childNodes[0];
//	  alert(tableBody.type);
//      if ( tableBody.childNodes.length > 0)
//      {
//	  for (var i=0;i<tableBody.childNodes.length; i++)
//		{
//		 var currentTd = tableBody.childNodes[i].childNodes[0];
//	
//		 var listControl = currentTd.childNodes[0];

//		if (listControl.checked == true )
//			{
//			c1 = c1 + 1 ;		    
//			}
//		}
//	//alert(manish)	
//		if (c1==0 )
//		{
//		 alert("Please select atlest one Run Number")
//		 return false;
//		}}
//		
//		if(Page_ClientValidate())
//		{
//			return true;
//		}
//		else
//		{
//			 return false;
//		}
//	}		
//-->
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td valign="top" width="70%">
                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="Label1" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" AutoPostBack="True"
                                DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>&nbsp;&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/branch/editbranch.aspx?flg=3&amp;su=')">
                                <img alt="Add New Branch" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="Rangevalidator1" ControlToValidate="ddlbranch" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Branch Name"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlcustomer" AutoPostBack="True" runat="server" CssClass="fr2"
                                DataTextField="customername" DataValueField="customerid">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')">
                                <img alt="Add New Customer" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="reqcustomer" ControlToValidate="ddlcustomer" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Customer Name"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Atm <font color="red"><b>*</b></font></span></td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlatm" runat="server" AutoPostBack="true" CssClass="fr2" DataTextField="atmnumber"
                                DataValueField="atmid">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/atm/atm/editatm.aspx?flg=3&amp;su=')">
                                <img alt="Add New Atm" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="Rangevalidator2" ControlToValidate="ddlatm" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Atm"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlshift" AutoPostBack="True" runat="server" CssClass="fr2"
                                DataTextField="shiftname" DataValueField="shiftid">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/shift/editshift.aspx?flg=3&amp;su=')">
                                <img alt="Add New Shift" src="../../images/new.gif" border="0"></a>
                            <asp:RangeValidator ID="Rangevalidator3" ControlToValidate="ddlshift" runat="server"
                                CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Shift"
                                MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">
                                <asp:Label ID="msrun" runat="server">Master Run</asp:Label><font color="red"> <b>*</b></font></span></td>
                        <td valign="top">
                            <asp:CheckBox ID="cbremoveall" Text="Remove All" OnClick="javascript: return SelectAll(this.checked, this.id,'cblrun');"
                                CssClass="normalTextSmallerBold" runat="server"></asp:CheckBox>
                            &nbsp;<asp:CheckBoxList ID="cblrun" runat="server" CssClass="normalTextSmallerBold"
                                RepeatDirection="Vertical" DataTextField="runno" DataValueField="masterrunid">
                            </asp:CheckBoxList>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblmodifiedby" runat="server">Remove By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblmodifiedon" runat="server">Remove On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td valign="top">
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
                            <input id="btnclose" accesskey="c" runat="server" type="button" value="Cancel">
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
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
            
        </tr>
    </table>
</asp:Content>
