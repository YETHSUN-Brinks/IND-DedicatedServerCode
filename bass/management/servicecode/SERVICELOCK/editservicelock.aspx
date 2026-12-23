<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editservicelock" MasterPageFile="~/MPBASSMain.master"  CodeFile="editservicelock.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="~/../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Service&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Add 
												Service to Interface</font> </font></font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


			<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Interface <font color="red">
												<b>*</b></font></span></td>
									<td vAlign="top"><asp:dropdownlist id="ddlinterface" Runat="server" AutoPostBack="True" DataValueField="interfaceid" DataTextField="interfacename"
											CssClass="fr2"></asp:dropdownlist>&nbsp;
										<asp:rangevalidator id="Rngddlinterface" Runat="server" CssClass="normalTextSmaller" Type="integer" MaximumValue="999999"
											MinimumValue="1" ControlToValidate="ddlinterface" ErrorMessage="Please select branch " Display="Dynamic"></asp:rangevalidator></td>
								</tr>
								 <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Service Group</span>
            </td>
            <td valign="middle" width="65%" bgColor="#eeeeee">
               <asp:dropdownlist id="ddlservicegrp" Runat="server" AutoPostBack="True" 
                    DataValueField="servicegroupid" DataTextField="servicegroup"
											CssClass="fr2" ></asp:dropdownlist>
            </td>
            
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Service Sub Group</span>
            </td>
            <td valign="middle" width="65%" >
               
                                    <asp:dropdownlist id="ddlservicesubgrp" Runat="server" AutoPostBack="True" DataValueField="servicesubgroupid" DataTextField="servicesubgroup"
											CssClass="fr2"></asp:dropdownlist>
            
              
            </td>
         
        </tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Service Type</span></td>
									<td vAlign="top"  width="75%">
										<table width="100%">
											<tr>
												<td vAlign="top" bgColor="#eeeeee" width="85%">
													<asp:checkboxlist id="cblservice" Runat="server" DataValueField="servicetypeid" RepeatColumns="2" DataTextField="servicetype"
														CssClass="normalTextSmallerbold"></asp:checkboxlist>
												</td>
												<td vAlign="top" bgColor="#eeeeee" width="15%">
													<asp:CheckBox ID="cbholiday" OnClick="javascript: return SelectAll (this.checked, this.id,'cblservice');"
														Runat="server" Text="Select All" CssClass="normalTextSmallerbold"></asp:CheckBox>
												</td>
											</tr>
										</table>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
									<td vAlign="top"><asp:textbox id="txtremarks" Runat="server" CssClass="fr2" Rows="4" TextMode="MultiLine" Width="320px"
											MaxLength="500"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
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
												<td width="25%">&nbsp;</td>
												<td vAlign="top" align="left" width="8%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server"></td>
												<td vAlign="top" align="left" width="15%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
														runat="server"></td>
												<td vAlign="top" align="left" width="10%"><input accessKey="c" id="btnclose" runat="server" type="button" value="Cancel"></td>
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
				
			</TABLE>
		</asp:Content>