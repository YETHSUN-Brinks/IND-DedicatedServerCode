<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.ComapnyMaster"  MasterPageFile ="~/MPBASSMain.master" CodeFile="CompanyMaster.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Billing Cust </font> 
                								
								
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
  <script>
      function myFunction() {
          document.getElementById("myForm").submit();
      }
</script>
<asp:UpdatePanel runat="server" >
<ContentTemplate>

		<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<TBODY>
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Company 
											Name <font color="red"><b>*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"> <asp:DropDownList runat="Server" ID="drpcustname" DataTextField="CompanyName" DataValueField="CompanyId" width="50%"></asp:DropDownList>
                                   <%-- <asp:requiredfieldvalidator id="Requiredfieldvalidator2" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtcustname"
											ErrorMessage="Please enter Customer name" Display="Dynamic"></asp:requiredfieldvalidator>--%></td>
								</tr>
                                <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">State<font color="red"><b>*</b*</b></font></span></td>
									<td vAlign="top"><asp:dropdownlist id="ddlstatename" Runat="server" CssClass="fr2" DataValueField="stateid" DataTextField="statename" AutoPostBack="true" width="50%" ></asp:dropdownlist>&nbsp;
										 
										<asp:rangevalidator id="rvcityname" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlstatename"
											ErrorMessage="Please select state" Display="Dynamic" MinimumValue="1" MaximumValue="999999">*</asp:rangevalidator></td>
                                            <td vAlign="top"><asp:Label runat="server" ID="lblstatecode"></asp:Label></td> 
								</tr>
                          
                                <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address <font color="red">
												<b>*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtaddress" Runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
											Width="320" Rows="4"></asp:textbox><asp:requiredfieldvalidator id="reqadd" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtaddress"
											ErrorMessage="Please enter address" Display="Dynamic">*</asp:requiredfieldvalidator></td>
								</tr>
                               
                                <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">PAN 
											No. <font color="red"><b>*</b*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtpan" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox>
                                    <asp:requiredfieldvalidator id="Requiredfieldvalidator2"  Display="Dynamic" ErrorMessage="Please enter PAN Number" runat="server" 
											ControlToValidate="txtpan">*</asp:requiredfieldvalidator>
                                             <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtpan"  CssClass="normalTextSmaller"
                    Display="Dynamic" ForeColor="Red" ErrorMessage="InValid PAN Card" ValidationExpression="^[\w]{3}(p|P|c|C|h|H|f|F|a|A|t|T|b|B|l|L|j|J|g|G)[\w][\d]{4}[\w]$"></asp:RegularExpressionValidator>  
                                    <!--asp:requiredfieldvalidator id="Requiredfieldvalidator5"  Display="Dynamic" ErrorMessage="Please enter pin code"
											ControlToValidate="txttelephone">*</asp:requiredfieldvalidator--></td>
								</tr>
								
								 <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">GSTIN <font color="red"><b>*</b*</b></font></span></td>
									<td vAlign="top" ><asp:textbox id="txtgstin" Runat="server" CssClass="fr2"  ></asp:textbox>
                                    <asp:requiredfieldvalidator id="Requiredfieldvalidator7"  Display="Dynamic" ErrorMessage="Please enter GSTIN" runat="server" 
											ControlToValidate="txtgstin">*</asp:requiredfieldvalidator>
                                         <%--   <asp:CustomValidator ID="CustomValidator1" runat="server" ForeColor="Red" ErrorMessage="Invalid GSTIN" CssClass="normalTextSmaller"
    OnServerValidate="Validate_GSTIN" ControlToValidate="txtgstin"></asp:CustomValidator>
                                            --%>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtgstin"
    ValidationExpression="^[a-zA-Z0-9\s]{0,15}$" ErrorMessage="*Valid characters: Alphabets and numbers.Maximum 15 characters allow" CssClass="normalTextSmaller" />
                                            </td>
								</tr>
								
									<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Bank Name <font color="red"><b>*</b*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtbankname" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox><asp:requiredfieldvalidator id="reqbankname"  Display="Dynamic" ErrorMessage="Please enter bank name" runat="server" 
											ControlToValidate="txtbankname">*</asp:requiredfieldvalidator></td>
								</tr>
								 
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Bank Address <font color="red"><b>*</b*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtbankaddress" Runat="server" CssClass="fr2" MaxLength="20" TextMode="MultiLine"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator6"  Display="Dynamic" ErrorMessage="Please enter bank address" runat="server" 
											ControlToValidate="txtbankaddress">*</asp:requiredfieldvalidator></td>
								</tr> 
								 <tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">IFSC Code <font color="red"><b>*</b*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtifsccode" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox><asp:requiredfieldvalidator id="reqifsc" runat="server"   Display="Dynamic" ErrorMessage="Please enter IFSC Code" runat="server" 
											ControlToValidate="txtifsccode">*</asp:requiredfieldvalidator>
                                             <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtifsccode"  CssClass="normalTextSmaller"
                    Display="Dynamic" ForeColor="Red" ErrorMessage="InValid IFSC Code" ValidationExpression="[A-Z|a-z]{4}[0][a-zA-Z0-9]{6}$"></asp:RegularExpressionValidator>  
                                            </td>
								</tr>
								 
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Account Number <font color="red"><b>*</b*</b></font></span>
									</td>
									<td vAlign="top"><asp:textbox id="txtbank" Runat="server" CssClass="fr2" MaxLength="20"></asp:textbox><!--asp:requiredfieldvalidator id="Requiredfieldvalidator6"  Display="Dynamic" ErrorMessage="Please enter fax no"
											ControlToValidate="txtfaxno">*</asp:requiredfieldvalidator--></td>
								</tr>
								 
								<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblrating" Runat="server">GST compliance rating</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtgstrating" runat="server" CssClass="fr2" MaxLength="40"></asp:textbox></td>
								</tr>
								 
								<tr>
									<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
											HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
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
												<td width="26.9%">&nbsp;</td>
												<td vAlign="top" align="right" width="10%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
												</td>
												<td vAlign="top" align="right" width="10%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
														runat="server">
												<td vAlign="top" align="left" width="10%"><input id="btnclose" accessKey="c" runat="server" type="button" value="Cancel"></td>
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
	</ContentTemplate>
</asp:UpdatePanel>
    </asp:Content>				