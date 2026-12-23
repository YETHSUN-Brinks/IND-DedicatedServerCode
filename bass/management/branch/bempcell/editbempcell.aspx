<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editbempcell"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editbempcell.aspx.vb" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Communication<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Cellular<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Mobile User Allotcatn. </font>						
</asp:content>


<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
    <script language="javascript">
<!--
		function getRevoked(allot)
		{			
			var revok = document.getElementById("txtdate");
			var rdt = new String(revok.value);
			var adt = new String(allot);
			var rvalu = rdt.split('/');
			var avalu = adt.split('/');			
			
			if(parseInt(rvalu[2]) < parseInt(avalu[2])) //enter year == cur year
			{							
				alert('You can not enter revoke date for previous years. Please enter correct revoked date.');
				//dt.focus();							
				return false;
			}
			if(parseInt(rvalu[1]) < parseInt(avalu[1])) //enter year == cur year
			{							
				alert('You can not enter revoke for previous months. Please enter correct revoked date.');
				//dt.focus();							
				return false;
			}			
		}
		
		
		
		
//-->
</script>
	
<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top"><asp:dropdownlist id="ddlbranch" Runat="server" CssClass="fr2" DataValueField="branchid" DataTextField="branchname" AutoPostBack="True"  ></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="Rngddlbranch" Runat="server" ControlToValidate="ddlbranch" MinimumValue="1"
										MaximumValue="999999" ErrorMessage="Please select branch " Type="integer" Display="Dynamic" CssClass="normalTextSmaller"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlemployee" Runat="server" CssClass="fr2" DataValueField="employeeid" DataTextField="fullnamecode"></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../bemp/editbranchemployees.aspx?flg=3&amp;su=')"><IMG alt="Add New Employee" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="Rangevalidator2" Runat="server" ControlToValidate="ddlemployee" MinimumValue="1"
										MaximumValue="999999" ErrorMessage="Please select Employee " Type="integer" Display="Dynamic" CssClass="normalTextSmaller"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Cellular 
										No<font color="red"> <b>*</b></font></span></td>
								<td vAlign="top"><asp:dropdownlist id="ddlcell" Runat="server" CssClass="fr2" DataValueField="cellularid" DataTextField="cellnumber"></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../cellular/editcellularmaster.aspx?flg=3&amp;su=')"><IMG alt="Add New Cell No" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="Rangevalidator3" Runat="server" ControlToValidate="ddlcell" MinimumValue="1"
										MaximumValue="999999" ErrorMessage="Please select Employee " Type="integer" Display="Dynamic" CssClass="normalTextSmaller"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%">
									<asp:Label ID="lbldate" CssClass="normalTextSmallerBold" Runat="server"></asp:Label>
									<span class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee" ><asp:textbox id="txtdate" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
									<span class="normalTextSmallerBold"><font color="red">(dd/mm/yyyy)</font> </span>
									<asp:requiredfieldvalidator id="Requiredfieldvalidator26" Runat="server" ControlToValidate="txtdate" cssclass="normalTextSmaller"
										ErrorMessage="Please enter  Date" Display="Dynamic"></asp:requiredfieldvalidator>
									<asp:RegularExpressionValidator ID="rgtxtstatusdate" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtdate"
										ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
										ErrorMessage="Please enter proper  date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator>
								</td>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top"><asp:textbox id="txtremarks" Runat="server" MaxLength="250" CssClass="fr2" TextMode="MultiLine"
										Rows='4' Width='320'></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
										HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
											text="Please select Vendor Name"></asp:label></font></td>
							</tr>
							<tr>
								<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
											text="Please select Product Name"></asp:label></font></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="25%"></td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
													Accesskey="e"></td>
											<td vAlign="top" align="left" width="10%"><input id="btnclose" name="btnclose" runat="server" type="button" value="Cancel" accesskey="c">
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
										are required fields</span>&nbsp;
								</td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
							</tr>
							</table> 
					
	</asp:Content> 