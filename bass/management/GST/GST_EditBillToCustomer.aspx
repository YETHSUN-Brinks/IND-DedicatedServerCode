
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.GST_EditBillToCustomer"  MasterPageFile ="~/MPBASSMain.master" CodeFile="GST_EditBillToCustomer.aspx.vb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;
        <img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Billing Cust </font> 
                								
    


    <script language="javascript" type="text/javascript">
// <![CDATA[



      

// ]]>
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
    <table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<TBODY>
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">
                                        billing Customer <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><%--<asp:textbox id="txtcustname" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox>--%>
                                    <asp:dropdownlist id="txtcustname" DataTextField="billtocustomer" DataValueField="billtocustomerid"  Runat="server" Width="250px"	></asp:dropdownlist>
                                     	<asp:rangevalidator id="rvcustname" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtcustname"
											ErrorMessage="Please select Customer Name" Display="Dynamic" MinimumValue="1" MaximumValue="999999">*</asp:rangevalidator>
                                            <asp:HiddenField ID="hdnCustID" runat="server" />
                                            </td>
								</tr>
                                
						
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">State Name<font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlStateName" Runat="server" CssClass="fr2" DataValueField="stateid" DataTextField="statename" Width="200px"></asp:dropdownlist>&nbsp;
									<%--	<A href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>--%>
					                                 	<asp:rangevalidator id="Rangevalidator1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlStateName"
											ErrorMessage="Please select State" Display="Dynamic" MinimumValue="1" MaximumValue="999999">*</asp:rangevalidator></td>
								</tr>
									<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Bank Name</span></td>
									<td vAlign="top" ><asp:textbox id="txtBankName" Runat="server" CssClass="fr2" MaxLength="200"></asp:textbox><asp:requiredfieldvalidator id="rvpincode" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtBankName"
											ErrorMessage="Please enter Bank Name">*</asp:requiredfieldvalidator></td>
								</tr>
									<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Bank Address <font color="red">
												<b>*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtcustaddress" Runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
											Width="320" Rows="4"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtcustaddress"
											ErrorMessage="Please enter Bank address" Display="Dynamic">*</asp:requiredfieldvalidator></td>
								</tr>

                                	<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Account No<font color="red">
												<b>*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtAccNo" Runat="server" CssClass="fr2" MaxLength="25" 
											Width="320" Rows="4"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator4" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtAccNo" 
											ErrorMessage="Please enter Account Number" Display="Dynamic">*</asp:requiredfieldvalidator></td>
								</tr>

                                	<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">IFSC Code<font color="red">
												<b>*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtIFSCCd" Runat="server" CssClass="fr2" MaxLength="11" 
											Width="320" Rows="4"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator5" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtIFSCCd"
											ErrorMessage="Please enter IFSC Code" Display="Dynamic">*</asp:requiredfieldvalidator></td>
								</tr>
                                <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">PAN <font color="red">
												<b></b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtPAN" Runat="server" CssClass="fr2" MaxLength="11"></asp:textbox>
                                    <asp:requiredfieldvalidator id="Requiredfieldvalidator6"  Display="Dynamic" ErrorMessage="Please enter PAN" runat="server" 
											ControlToValidate="txtPAN">*</asp:requiredfieldvalidator>
                                         <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtPAN"  CssClass="normalTextSmaller"
                    Display="Dynamic" ForeColor="Red" ErrorMessage="InValid PAN Card" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}">*</asp:RegularExpressionValidator>
                                            
                                            </td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">GSTIN
											 <font color="red"><b></b></font></span>
									</td>
									<td vAlign="top" ><asp:textbox id="txtGSTIN" Runat="server" CssClass="fr2" MaxLength="15"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator7"  Display="Dynamic" ErrorMessage="Please enter GSTIN" runat="server"
											ControlToValidate="txtGSTIN">*</asp:requiredfieldvalidator></td>
								</tr>
								
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">BANK Details</span></td>
									<td vAlign="top" ><asp:textbox id="txtbankdetails" Runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
											Width="300px"></asp:textbox>
                                            <asp:requiredfieldvalidator id="Requiredfieldvalidator89"  Display="Dynamic" ErrorMessage="Please Enter the Bank Details" runat="server"
											ControlToValidate="txtbankdetails">*</asp:requiredfieldvalidator>
                                            
                                            </td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"></td>
									
								</tr>
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblGSTRegistered" Runat="server">GST Registered</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top">
                                 <%--   <asp:textbox id="txtGSTRegistered" runat="server" CssClass="fr2" MaxLength="40" Enabled="true"></asp:textbox>--%>
<asp:RadioButtonList ID="rdlYesNo" runat="server" RepeatDirection="Horizontal"   class="normalTextSmallerBold">
            <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
            <asp:ListItem Text="No" Value="No"></asp:ListItem>
        </asp:RadioButtonList> <asp:RequiredFieldValidator ID="rfvrdlYesNo" runat="server" ControlToValidate="rdlYesNo"
            Display="Dynamic" ErrorMessage="Select Yes Or No.">*</asp:RequiredFieldValidator>
                                     
                                    </td>
								</tr>
								<tr>
									<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
											HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary>
                                            
                                            <asp:Label ID="lblmsg" style="margin-left :170px; color:red;" runat="server"></asp:Label>
                                            </td>
								</tr>
<%--								<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" text="Please select Vendor Name"
												Visible="False"></asp:label></font></td>
								</tr>
								<tr>
									<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" text="Please select Product Name"
												Visible="False"></asp:label></font></td>
								</tr>--%>
								<tr>
									<td width="100%" colSpan="2">
										<table cellSpacing="2" cellPadding="3" width="100%" border="0">
											<tr>
												<td width="26.9%">&nbsp;</td>
												<td vAlign="top" align="right" width="10%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server"  >
												</td>
												<td vAlign="top" align="right" width="10%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave" 
														runat="server">
												<td vAlign="top" align="left" width="10%"><input id="btnclose" accessKey="c" runat="server" type="button" value="Cancel"  ></td>
												<td width="43%">&nbsp;</td>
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
									<td vAlign="top" align="center" colSpan="2">
                                    </td>
								</tr>
							</TBODY>
						</table>

</asp:Content>

