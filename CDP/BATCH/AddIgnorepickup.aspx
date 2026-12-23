<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AddIgnorepickup.aspx.vb" Inherits="BASS.AddIgnorepickup"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Stop Entry&nbsp;</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

    <script language="javascript" src="../Ajax/JS/52.js"></script>

    <script language="javascript">
function SelectAll(chkVal, idVal,conName) 
			{
			
				var conlength = conName.length;
				var frm = document.forms[0];
				
				if (idVal.indexOf('conName') != -1 && chkVal == true)
					  alert(5);
						for (i=0; i<frm.length; i++) {
								if (idVal.indexOf (idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
										if(chkVal == true) {
											frm.elements[i].checked = true; 
										 } 
										else  {
											frm.elements[i].checked = false; 
										}
									 } 
							}
							}
							
function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				var vC=0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('chkPending') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
								}
					
					}
				if (vCount==0)
				{
					
					alert('Please Select atleast One Pending Stop')
					return false;
					
				}
			
			
				if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		//return true;
				}
    </script>

    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server" Text="You are Ignoring Pickup Information"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" >
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                    DataValueField="branchid" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Branch" ControlToValidate="ddlbranch"
                    Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    <asp:Label ID="lblsearch" Runat="server"   Visible="False"></asp:Label>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Billing Customer <font color="red"><b>*</b></font></span></td>
            <td valign="top"  bgcolor="#eeeeee">
                <asp:DropDownList ID="dllbillcst" runat="server" CssClass="fr2" DataValueField="billtocustomerid"
                     DataTextField="billtocustomer">
                </asp:DropDownList><asp:RangeValidator ID="RangeValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Billing Customer" ControlToValidate="dllbillcst"
                    Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmallerBold" valign="top" width="25%">
                Service Customer<font color="red"><b>*</b></font>
            </td>
            <td valign="top">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                            <asp:CheckBoxList ID="chklcustname" runat="server" CssClass="normaltextsmaller" DataTextField="customername"
                                 DataValueField="customerid" RepeatColumns="3">
                            </asp:CheckBoxList>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox ID="Chkallcust"  runat="server" Text="Select All"
                                CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'chklcustname');">
                            </asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmallerBold" valign="top" width="25%">
                Stop ID
            </td>
            <td  valign =top  align="left" width="75%" > 
                <asp:TextBox ID="txtstop" runat="server" CssClass="fr2"></asp:TextBox>&nbsp;<asp:Label ID=if runat =server  CssClass ="normaltextsmallerBold" Text="Pickup Date"></asp:Label><asp:TextBox ID="txtpickupdate" runat="server"    Width =75px  CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator  CssClass ="normaltextsmaller" runat =server ID="rvpdate" ControlToValidate ="txtpickupdate" Display =Dynamic ErrorMessage ="Please Enter Pickup Date"></asp:RequiredFieldValidator> <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtpickupdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display=Dynamic >
                            </asp:RegularExpressionValidator>
                <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif" 
                    AlternateText="Search"  CausesValidation =true  ></asp:ImageButton>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmallerBold" valign="top">
                Pending Pickups
            <td valign="top">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%" >
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkPending"
                                RepeatDirection="Horizontal" DataTextField="stopname" DataValueField="cdpid"
                                RepeatColumns="2">
                            </asp:CheckBoxList></td>
                        <td align="right" valign="top" >
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkPending');"
                                Text="Select All" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Remarks<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" TextMode="MultiLine" Width="350px" runat="server" CssClass="fr2"
                    MaxLength="500" Height="56px"></asp:TextBox><asp:RequiredFieldValidator ID="rvremarks"
                        runat="server" ControlToValidate="txtremarks" Display="Dynamic" ErrorMessage="Please Enter Remarks"
                        CssClass="normalTextSmaller" ></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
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
                        <td valign="top" align="right" width="20%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server">
                        <td valign="top" align="left" width="30%">
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel" onclick ="cancelme('../Batch/Ignorelisting.aspx')">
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
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="100%" valign="bottom">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%">
                                        <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
         <tr>
            <td width="100%" colspan="2" style="height: 20px">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
