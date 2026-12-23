<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Editbatch.aspx.vb" Inherits="BASS.Editbatch"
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
							
							
	function cancelme(pageurl)
	{
		
		window.location.href=pageurl;
	  
	}
	
	
	function ValidationCheckadd(){
				var frm = document.forms[0];
				var vCount = 0;
				var vC=0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('chklcitcustomer') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
								}
					
					
					}
					
				if (vCount==0)
				{
					alert('Please Select atleast One Customer')
					return false;
					
				}
				
							
			}
			
			function ValidationCheckrem(){
				var frm = document.forms[0];
				var vCount = 0;
				var vC=0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('chklremccst') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
								}
					
					
					}
					
				if (vCount==0)
				{
					alert('Please Select atleast One Customer')
					return false;
					
				}
				
							
			}
			
			
			
    </script>

    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" Text="You are Editing the Batch information" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="normalTextSmallerBold" valign="top" width="25%">
                            Branch
                        </td>
                        <td valign="top" align="left" width="62%">
                            <asp:Label ID="lblbranch" CssClass="normalTextSmaller" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmallerBold" valign="top" width="25%">
                            Service Customer
                        </td>
                        <td valign="top" align="left" width="62%" bgcolor="#eeeeee">
                            <asp:CheckBoxList ID="chklcitcustomer" runat="server" CssClass="normaltextsmaller"
                                DataTextField="customername" DataValueField="customerid" RepeatColumns="3">
                            </asp:CheckBoxList>
                        <td valign="middle" width="13%">
                            <asp:CheckBox ID="Chkallcust" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'chklcitcustomer');"></asp:CheckBox></td>
                    </tr>
                    <tr>
                        <td class="normalTextSmallerBold" valign="top" width="25%">
                            Batch Date</td>
                        <td valign="top" align="left" width="62%">
                            <asp:TextBox ID="txtbatchdate" runat="server" CssClass="fr2" Width="100px" MaxLength="10"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revbatchdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtbatchdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" Display="Dynamic">
                            </asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmallerBold" valign="top" width="25%">
                            From Pickup Date</td>
                        <td valign="top" align="left" width="62%" bgcolor="#eeeeee">
                            <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2" Width="100px"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revfromdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" Display="Dynamic">
                            </asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmallerBold" valign="top" width="25%">
                            To pickup Date</td>
                        <td valign="top" align="left" width="62%">
                            <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" Width="100px"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revtodate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" Display="Dynamic">
                            </asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="25%">
                        </td>
                        <td valign="top" align="left" colspan="4">
                            <input id="lbsubmits" type="Submit" value="Submit" name="lbsubmit" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmaller" align="center" colspan="4">
                            <asp:Label ID="lblmessage" runat="server" ForeColor="Red" Font-Size="8" Font-Bold="true"
                                EnableViewState="False"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="Label1" Text="Following Service Customers are allready included into the batch, Select to remove"
                                runat="server"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="normalTextSmallerBold" valign="top" width="25%">
                            Service Customer
                        </td>
                        <td valign="top" align="left" width="62%" bgcolor="#eeeeee">
                            <asp:CheckBoxList ID="chklremccst" runat="server" CssClass="normaltextsmaller" DataTextField="customername"
                                DataValueField="customerid" RepeatColumns="3">
                            </asp:CheckBoxList>
                        <td valign="middle" width="13%">
                            <asp:CheckBox ID="chkallcstrem" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'chklremccst');"></asp:CheckBox></td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="25%">
                        </td>
                        <td valign="top" align="left" colspan="4">
                            <input id="lbremoves" type="Submit" value="Remove" name="lbremove" runat="server" />
                            <input id="lbclose" type="button" value="Cancel" name="lbcancel" runat="server">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmaller" align="center" colspan="4">
                            <asp:Label ID="lblmessage1" runat="server" ForeColor="Red" Font-Size="8" Font-Bold="true"
                                EnableViewState="False"></asp:Label></td>
                    </tr>
                </table>
            </td>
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
    </table>
</asp:Content>
