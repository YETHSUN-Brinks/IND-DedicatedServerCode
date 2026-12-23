<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.edittimezone"  MasterPageFile ="~/MPBASSMain.master" CodeFile="edittimezone.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Location<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Time Zone</font> </asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">



						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="Label1" Runat="server"></asp:label></td>
							</tr>
									<tr>
										<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
									</tr>
									
									<tr>
										
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Time Zone <font color="red">
													<b>*</b></font></span></td>
										
					
						               <td vAlign="top" ><asp:textbox id="txttimezone" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox>
						               <asp:requiredfieldvalidator id="rfvtimezone" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txttimezone"
							           ErrorMessage="Please enter timezone" Display="Dynamic"></asp:requiredfieldvalidator></td>
							      </tr>
							      <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Time 
											Difference <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txttimediff" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="rfvtxttimediff" Runat="server" Display="Dynamic" ErrorMessage="Please enter time diiference"
											ControlToValidate="txttimediff" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
								</tr>
					        <tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" ><asp:textbox id="txtremarks" Runat="server" MaxLength="400" CssClass="fr2" TextMode=MultiLine Width=300></asp:textbox></td>
							</tr>

					<tr>
						<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
						<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
					</tr>
					<tr>
						<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server" >Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
						<td vAlign="top" ><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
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
						<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
					</tr>
			
			</TABLE>
	</asp:Content>		