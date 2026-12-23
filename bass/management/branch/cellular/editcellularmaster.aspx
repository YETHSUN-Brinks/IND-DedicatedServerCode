<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editcellularmaster" MasterPageFile ="~/MPBASSMain.master"  CodeFile="editcellularmaster.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Communication<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Cellular<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp; Edit Mobile Numbers</font>
								
</asp:Content> 
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Cellular 
										Number <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" ><asp:textbox id="txtcellno" Runat="server" CssClass="fr2" MaxLength="50" tabIndex="1"></asp:textbox><asp:requiredfieldvalidator id="rfvbranch" Runat="server" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please enter Celluar No."
										CssClass="normalTextSmaller" ControlToValidate="txtcellno"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Cellular 
										Description <font color="red"><b></b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtcelldscrp" Runat="server" CssClass="fr2" MaxLength="50" tabIndex="2"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%" style="HEIGHT: 16px"><span class="normalTextSmallerBold">Branch
										<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" style="HEIGHT: 16px" ><asp:dropdownlist id="ddlbranch" Runat="server" CssClass="fr2" DataValueField="branchid" DataTextField="branchname"
										tabIndex="4"></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="Rngddlbranch" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlbranch"
										MinimumValue="1" MaximumValue="999999" ErrorMessage="Please Select Branch " Display="Dynamic"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top"  bgColor="#eeeeee">
									<asp:textbox id="txtremarks" Runat="server" CssClass="fr2" MaxLength="500" tabIndex="6" Rows='4' Width='320'
										TextMode="MultiLine"></asp:textbox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"
										tabIndex="7"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"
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
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s">
											</td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
													Accesskey="e">
											<td vAlign="top" align="left" width="10%"><input id="btnclose"  runat="server" type="button" value="Cancel" accesskey="c">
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
								<td vAlign="top" colSpan="2" ><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
							<tr>
									<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
							</tr>
						</table>
		</asp:Content> 			