<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editnetworkeemp" MasterPageFile ="~/MPBASSMain.master"  CodeFile="editnetworkemp.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Switch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Switch Emp Details</font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
						<tr>
							<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
						</tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold"> <font color="red"><b></b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="ATM" ID="rdbatm"
                        runat="server" GroupName="lob" AutoPostBack="true"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="CIT" ID="rdbcit"
                        runat="server" GroupName="lob" AutoPostBack="true"></asp:RadioButton>
                </td>
            </tr>
                         <tr>
                             <td valign="top" align="left" width="25%"></td>
                         
                       </tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Billing 
									Customer / Switch <font color="red"><b>*</b></font></span></td>
							<td vAlign="top">
								<asp:dropdownlist id="ddlnetwork" Runat="server" CssClass="fr2" DataTextField="networkname" DataValueField="networkid"></asp:dropdownlist>&nbsp;
								<A href="javascript:GetUrl('../switch/editnetwork.aspx?flg=3&amp;su=')"><IMG alt="Add New Switch" src="../../../images/new.gif" border="0"></A>
								<asp:rangevalidator id="rngddlnetworkcomp" MinimumValue="1" MaximumValue="9999999" Runat="server" CssClass="normalTextSmaller"
									Display="Dynamic" ErrorMessage="Please select Network Company" ControlToValidate="ddlnetwork"></asp:rangevalidator></td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Switch 
									Employee Code <font color="red"><b>*</b></font></span>
							</td>
							<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="Txtnetworkempcode" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="rfvnetworkempcode" Runat="server" Display="Dynamic" ErrorMessage="Please enter Employee code"
									ControlToValidate="txtnetworkempcode" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Switch 
									Employee Name <font color="red"><b>*</b></font></span>
							</td>
							<td vAlign="top"><asp:textbox id="txtnetworkempname" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="rfvnetworkempname" Runat="server" Display="Dynamic" ErrorMessage="Please enter Employee name"
									ControlToValidate="txtnetworkempname" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Telephone</span></td>
							<td vAlign="top" bgColor="#eeeeee">
								<asp:textbox id="txttelephone" Runat="server" CssClass="fr2" MaxLength="25"></asp:textbox>
							</td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Cell 
									Number</span></td>
							<td vAlign="top">
								<asp:textbox id="txtcellnumber" Runat="server" CssClass="fr2" MaxLength="25"></asp:textbox>
							</td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Email </span>
							</td>
							<td vAlign="top" bgColor="#eeeeee">
								<asp:textbox id="Txtemail" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>
								<asp:RegularExpressionValidator id="RegularExpressionValidator1" runat="server" ErrorMessage="Plese Enter Valid Email ID"
									CssClass="normalTextSmaller" ControlToValidate="Txtemail" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator></td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Status <font color="red">
										<b>*</b></font></span></td>
							<td vAlign="top">
								<asp:dropdownlist id="ddlstatus" Runat="server" CssClass="fr2" DataTextField="statusname" DataValueField="statusid"></asp:dropdownlist>
								&nbsp; <A href="javascript:GetUrl('../../general/status/editstatus.aspx?flg=3&amp;su=')">
									<IMG alt="Add New Status" src="../../../images/new.gif" border="0"></A>
								<asp:rangevalidator id="rngddlstatus" MinimumValue="1" MaximumValue="9999999" Runat="server" CssClass="normalTextSmaller"
									Display="Dynamic" ErrorMessage="Please select Status" ControlToValidate="ddlstatus"></asp:rangevalidator></td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
							<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" MaxLength="400" CssClass="fr2" TextMode="MultiLine"
									Rows="4" Width="320"></asp:textbox></td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
							<td vAlign="top"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
						</tr>
						<tr>
							<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server"></asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
							<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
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
										<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
										<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
												Accesskey="e"></td>
										<td vAlign="top" align="left" width="10%"><input id="btnclose" runat="server" type="button" value="Cancel" accesskey="c">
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
							<td align="center" width="100%" colSpan="2"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
						</tr>
					</table>
			</asp:Content>	