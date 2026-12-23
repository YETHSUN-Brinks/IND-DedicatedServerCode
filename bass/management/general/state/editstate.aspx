<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editstate"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editstate.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Location<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit State</font> 										
</asp:Content> 
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


	
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">State 
										Code <font color="red"><b>*</b></font></span></td>
								<td vAlign="top" ><asp:textbox id="txtstatecode" Runat="server" CssClass="fr2" MaxLength="5"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" Display="Dynamic" ErrorMessage="Please enter state code"
										ControlToValidate="txtstatecode" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">State 
										Name <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtstatename" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="rfvstate" Runat="server" Display="Dynamic" ErrorMessage="Please enter state name"
										ControlToValidate="txtstatename" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Country Name<font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:dropdownlist id="ddlcountry" Runat="server" CssClass="fr2" DataTextField="countryname" DataValueField="countryid" AutoPostBack =True ></asp:dropdownlist>
									&nbsp;<a href="javascript:GetUrl('../../general/country/editcountry.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" border="0" alt="Add New country"></a>
									<asp:rangevalidator id="rngddlcity" MinimumValue="1" MaximumValue="9999999" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Country name" ControlToValidate="ddlcountry"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Zone Name<font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:dropdownlist id="ddlzonename" Runat="server" CssClass="fr2" DataTextField="zonename" DataValueField="zoneid"  ></asp:dropdownlist>
									&nbsp;<a href="javascript:GetUrl('../../general/zone/editzone.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" border="0" alt="Add new Zone "></a>
									<asp:rangevalidator id="Rangevalidator1" MinimumValue="1" MaximumValue="9999999" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Zone name" ControlToValidate="ddlzonename"></asp:rangevalidator></td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" ><asp:textbox id="txtremarks" Runat="server" MaxLength="400" CssClass="fr2" TextMode=MultiLine Width=300></asp:textbox></td>
							</tr>

							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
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
											<td width="25%"></td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server" Accesskey="e"></td>
											<td vAlign="top" align="left" width="10%"><input id=btnclose runat="server" type="button" value="Cancel" accesskey="c">
											<td>&nbsp;</td>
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
