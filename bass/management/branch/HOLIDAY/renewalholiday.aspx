
<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.renewalholiday"  MasterPageFile ="~/MPBASSMain.master" CodeFile="renewalholiday.aspx.vb" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Holiday<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Renewal Holiday</font> 
								
</asp:Content> 
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
<script language=javascript>
		<!--
		function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cblbranch') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One Branch')
					return false;
					
				}
					else
				{
					return true;
				}
				}
	//-->
		</script>

		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Holiday <font color="red">
											<b>*</b></font></span>
								</td>
								<td vAlign="top"><asp:textbox id="txtholiday" ReadOnly ="true"  Runat="server" CssClass="fr2" MaxLength="50" tabIndex="1"></asp:textbox><asp:requiredfieldvalidator id="rfvbranch" Runat="server" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please enter Holiday"
										CssClass="normalTextSmaller" ControlToValidate="txtholiday"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><asp:label id="lbldate" runat="server" CssClass="normalTextSmallerBold" text="Holiday Date"></asp:label><span class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtholidaydate" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><span class="normalTextSmallerBold">(dd/mm/yyyy)
									</span>
									<asp:requiredfieldvalidator id="Requiredfieldvalidator26" Runat="server" Display="Dynamic" ErrorMessage="Please enter Holiday Date"
										ControlToValidate="txtholidaydate" cssclass="normalTextSmaller"></asp:requiredfieldvalidator>
									<asp:regularexpressionvalidator id="rgtxtstatusdate" Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
										ErrorMessage="Please enter proper date Ex. 01/02/2006" ControlToValidate="txtholidaydate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:regularexpressionvalidator></td>
							</tr>
							<tr>
							<td vAlign="top" align="left" width="25%"><asp:label id="Label1" runat="server" CssClass="normalTextSmallerBold" text="Branches"></asp:label><span class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
								</td>
												<td vAlign="top"  width="85%">
													<asp:checkboxlist id="cblbranch" Runat="server" DataValueField="branchid" RepeatColumns="4" DataTextField="branchname"
														CssClass="normalTextSmallerbold"></asp:checkboxlist>
												</td>
												<td vAlign="top"  width="15%">
													<asp:CheckBox ID="cbbranch" OnClick="javascript: return SelectAll (this.checked, this.id,'cblbranch');"
														Runat="server" Text="Select All" CssClass="normalTextSmallerbold"></asp:CheckBox>
												</td>
											</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"
										tabIndex="7"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"
										tabIndex="8"></asp:textbox></td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										ShowSummary="True" HeaderText="We have found following Errors" DisplayMode="BulletList"></asp:validationsummary></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" text="Please select Vendor Name"
											Visible="False"></asp:label></font></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" text="Please select Product Name"
											Visible="False"></asp:label></font></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="25%">&nbsp;</td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" onclick ="javascript: return ValidationCheck();" name="lbsubmit" runat="server" accesskey="s">
											</td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" onclick ="javascript: return ValidationCheck();" value="Submit &amp; Exit" name="lbSave" runat="server"
													Accesskey="e">
											<td vAlign="top" align="left" width="10%"><input id="btnclose" runat="server" type="button" value="Cancel" accesskey="c">
											</td>
											<td width="42%"></td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
							</tr>
						</table>
					
</asp:Content> 


<%--<%@ Page Language="VB" AutoEventWireup="false" CodeFile="renewalholiday.aspx.vb" Inherits="management_branch_HOLIDAY_renewalholiday" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
    </form>
</body>
</html>--%>

