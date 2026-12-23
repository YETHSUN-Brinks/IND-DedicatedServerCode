<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editbranch"  MasterPageFile ="~/MPBASSMain.master"  CodeFile="editbranch.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Location<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Branch Details</font> 
							
</asp:Content> 
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
	<script language="jscript">
function clear_value()
        {
                obj = window.event.srcElement;
                obj.setAttribute("persistValue","");
        }

function divert_entry()
        {
                obj = window.event.srcElement;
                //debugger;
                if  (obj.getAttribute("persistValue") == null)
                        obj.setAttribute("persistValue","");                           
                var iKey;
                var eAny_Event = window.event;
               
                iKey = eAny_Event.keyCode;
               
                var sChr = String.fromCharCode(iKey);
                if (iKey == 13)
                {
                        obj.setAttribute("persistValue","");
                        return true;
                }

                if (iKey == 8)
                {
                        sDelete_Chr = obj.getAttribute("persistValue");
                        obj.setAttribute("persistValue", sDelete_Chr.substring(0,sDelete_Chr.length - 1));
                        sChr = '';
                }
                obj.setAttribute("persistValue",obj.getAttribute("persistValue") + sChr);
                lookupItem(obj);
                if (((iKey > 33 && iKey < 255) || (iKey == 8)) && (iKey != 40) && (iKey != 38)){
                        eAny_Event.returnValue = false;
                 }
        }

        function lookupItem(obj)
        {
                var sCurValue = obj.getAttribute("persistValue").toLowerCase();
                var bFound = false;
                var iIndex = obj.selectedIndex;
                var iNumOptions = obj.options.length;
                var iPos = 0;
                // Repeat until found or end of list is reached
                while ((!bFound) && (iPos < iNumOptions))
                {
                        // Do comparisons in lowercase
                        bFound = (obj.options[iPos].text.toLowerCase().indexOf(sCurValue)==0) ;
                        if (bFound)
                                iIndex = iPos;
                        iPos++;
                }
                if (bFound)
                        // Updated listbox
                        obj.selectedIndex = iIndex;
        }
		</script>

			<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch 
										Code <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top"><asp:textbox id="txtbranchcode" Runat="server" MaxLength="10" CssClass="fr2"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtbranchcode"
										ErrorMessage="Please enter Branch code" Display="Dynamic"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch 
										Name <font color="red"><b>*</b></font></span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtbranchname" Runat="server" MaxLength="100" CssClass="fr2"></asp:textbox><asp:requiredfieldvalidator id="rfvbranch" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtbranchname"
										ErrorMessage="Please enter Branch name" Display="Dynamic"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address</span></td>
								<td vAlign="top"><asp:textbox id="txtaddress" Runat="server" MaxLength="250" CssClass="fr2" Rows='4' Width='320'
										TextMode="MultiLine"></asp:textbox></td>
							</tr>
						
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">City<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:dropdownlist id="ddlcityname" Runat="server" CssClass="fr2" DataValueField="cityid" DataTextField="cityname"></asp:dropdownlist>
									&nbsp;<a href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" border="0" alt="Add New City"></a>
									<asp:rangevalidator id="rvcityname" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlcityname"
										ErrorMessage="Please select city" Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Time Zone<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" ><asp:dropdownlist id="ddltimezone" Runat="server" CssClass="fr2" DataValueField="timezoneid" DataTextField="timezone"></asp:dropdownlist>
									&nbsp;<a href="javascript:GetUrl('../../general/timezone/edittimezone.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" border="0" alt="Add New Time Zone"></a>
									<asp:rangevalidator id="Rangevalidator1" Runat="server" CssClass="normalTextSmaller" ControlToValidate="ddltimezone"
										ErrorMessage="Please select Time Zone" Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:rangevalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Pincode</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtpincode" Runat="server" MaxLength="6" CssClass="fr2"></asp:textbox>
									<asp:RangeValidator id="rvpincode" Type="Integer" Runat="server" CssClass="normalTextSmaller" MinimumValue="100001"
										MaximumValue="999999" ErrorMessage="Please enter proper Pincode" ControlToValidate="txtpincode"></asp:RangeValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Telephone </span>
								</td>
								<td vAlign="top" ><asp:textbox id="txttelephone" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Fax </span>
								</td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtfaxno" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Email Id</span></td>
								<td vAlign="top" ><asp:textbox id="txtemailid" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox><asp:regularexpressionvalidator id="revemailid" Runat="server" CssClass="normalTextSmaller" ControlToValidate="txtemailid"
										ErrorMessage="Please enter proper email Id" Display="Dynamic" ValidationExpression="\S+@\S+\.\S+"></asp:regularexpressionvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" MaxLength="250" CssClass="fr2" Rows='4' Width='320'
										TextMode="MultiLine"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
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
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
													runat="server">
											<td vAlign="top" align="left" width="10%"><input id="btnclose" runat="server" type="button" value="Cancel" accesskey="c" NAME="btnclose"></td>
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