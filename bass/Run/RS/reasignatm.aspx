<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.reasignatm" CodeFile="reasignatm.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="c">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;RouteSheet&nbsp;<img
                alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Reasign
                    Atm Officer </font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">

    <script language="javascript">
		function CheckAll(){		
			if(document.all.ctl00_CPH2_chkall.checked == true){
					//alert(document.all.ctl00_CPH2_countrouter.value)					
					for(i=0; i<document.all.ctl00_CPH2_countatm.value; i++){
						eval("document.all.ctl00_CPH2_cblatmid_"+i+".checked=true;")
					}	
				}
				else{
					for(i=0; i<document.all.ctl00_CPH2_countatm.value; i++){
						eval("document.all.ctl00_CPH2_cblatmid_"+i+".checked=false;")
					}	
				}
		}
		
		function CheckAllStop(){		
			if(document.all.ctl00_CPH2_cbstop.checked == true){
					//alert(document.all.ctl00_CPH2_countrouter.value)					
					for(i=0; i<document.all.ctl00_CPH2_hidstop.value; i++){
						eval("document.all.ctl00_CPH2_cblstop_"+i+".checked=true;")
					}	
				}
				else{
					for(i=0; i<document.all.ctl00_CPH2_countstop.value; i++){
						eval("document.all.ctl00_CPH2_cblstop_"+i+".checked=false;")
					}	
				}
		}

		function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('cblatmid') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					if (frm.elements[i].name.indexOf('cblstop') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One AtmID Or StopID')
					return false;
					
				}
					else
				{
					return true;
				}
					
				if (Page_ClientValidate()== true)
					{
						return true;
					}
						else
					{
						return false;
					}
			}	
			
	
		function Massage(a,msg){
			if (!a){
				alert("Please Select " + msg);
				return false;
			}
			return true;
		}
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" Text="You are Rasigning Atm to another Atm Officer" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 23px">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top" style="height: 23px">
                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller"></asp:Label>
                <asp:Label ID="lblbranchid" Visible="False" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 23px">
                <span class="normalTextSmallerBold">Run Date<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee" style="height: 23px">
                <asp:Label ID="lblrundate" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 23px">
                <span class="normalTextSmallerBold">From Run No<font color="red"> <b>*</b></font></span></td>
            <td valign="top" style="height: 23px">
                <asp:Label ID="lblrunno" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
        </tr>
        <tr>
            <td valign="middle" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Id<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <table width="100%" border="0">
                    <tr>
                        <td width="85%">
                           <%-- <asp:CheckBoxList ID="cblatmid" Enabled=false runat="server" DataTextField="atmnumber" DataValueField="dailyrunatmid"
                                CssClass="normalTextSmaller" RepeatDirection="Vertical" RepeatColumns="5">
                            </asp:CheckBoxList>
                            <input type="hidden" id="countatm" runat="server">--%>
                            <asp:DataList runat="server" CssClass="normalTextSmallerBold" DataKeyField="dailyrunatmid" CellPadding="0" CellSpacing="5" ID="dlatm" RepeatDirection=Vertical RepeatColumns=5>
                                <ItemTemplate>
                                   <asp:Label runat="server" id="lblatmnumber" Text='<%# DataBinder.Eval(Container.DataItem,"atmnumber") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:DataList>
                        </td>
                        <%--<td>
                            <asp:CheckBox runat="server" ID="chkall" Text="Select All" onClick="CheckAll()" CssClass="normalTextSmallerBold">
                            </asp:CheckBox>
                        </td>--%>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left" width="25%">
                <span class="normalTextSmallerBold">Stop Id<font color="red"> <b>*</b></font></span></td>
            <td valign="top">
                <table width="100%" border="0">
                    <tr>
                        <td width="85%">
                          <%--<asp:CheckBoxList    ID="cblstop" Enabled=false runat="server" DataTextField="atmnumber" DataValueField="dailyrunatmid"
                                CssClass="normalTextSmaller"  RepeatDirection="Vertical" RepeatColumns="5">
                            </asp:CheckBoxList>
                            <input type="hidden" id="hidstop" runat="server" name="Hidden1">--%>
                             <asp:DataList runat="server" DataKeyField="dailyrunatmid" CssClass="normalTextSmallerBold" CellPadding="0" CellSpacing="5" ID="dlstop" RepeatDirection=Vertical RepeatColumns=5>
                                <ItemTemplate>
                                   <asp:Label runat="server" id="lblstopname" Text='<%# DataBinder.Eval(Container.DataItem,"atmnumber") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:DataList>
                        </td>
                        <%--<td>
                            <asp:CheckBox runat="server" ID="cbstop" Text="Select All" onClick="CheckAllStop()"
                                CssClass="normalTextSmallerBold"></asp:CheckBox>
                        </td>--%>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Officer 1 <font color="red"><b>*</b></font></span></td>
                 <asp:Label ID="Label5" Visible="false" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
               <td valign="top" bgcolor="#eeeeee">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlatmo1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlatmoff1" Width="150px" runat="server" CssClass="fr2" DataTextField="empname"
                                DataValueField="employeeid" AutoPostBack="false">
                            </asp:DropDownList>
                             <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                              Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="ddlatmoff1"
                              Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
                </td>
           <%-- <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlatmoff1" runat="server" DataTextField="empname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Atm Officer" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="ddlatmoff1"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Reason<font color="red"> <b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList AutoPostBack="True" ID="ddlreasons" DataTextField="rejectedreason"
                    DataValueField="rejectedreasonid" runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/atm/ATMREJREASON/atmRejReason.aspx?flg=3&amp;su=')">
                    <img alt="Add New Reason" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator runat="server" ID="rgvreasons" ControlToValidate="ddlreasons"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Reason"
                    Type="Integer" MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Transfer Reason<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlreason" DataTextField="rejectedreason" DataValueField="rejectedreasonid"
                    runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp;
                <asp:RangeValidator runat="server" ID="rgvres" ControlToValidate="ddlreason" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Transfer Reason" Type="Integer"
                    MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" TextMode="MultiLine" Width="320"
                    Rows="4" MaxLength="250"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" Text="Please select Vendor Name" CssClass="normalTextSmaller"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" Text="Please select Product Name"
                        CssClass="normalTextSmaller" Visible="False"></asp:Label></font></td>
        </tr>
        <br />
        <tr>
        <td>
        </td>
            <td colspan="2">
                <font color="red" size="5">
                    <asp:Label ID="lblvalidateatm" runat="server" 
                        CssClass="normalTextSmaller" Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td>
                            <input id="lbsubmit" accesskey="s" type="submit" style="width:65" value="Submit" name="lbsubmit" 
                                runat="server">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" runat="server" accesskey="e" style="width:90" type="submit" 
                                value="Submit &amp; Exit" name="lbSave">
                        </td>
                        <td width="50%">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('rslist.aspx')"
                                value="Cancel" name="lbSave" runat="server"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
         <tr>
                                  <td colspan="2"  >
                                       <div runat="server" id="atmdiv" visible="false"  style="height:200px;overflow:auto;margin-left:10px "  >
                      <span class="normalTextSmaller"><font color="red"><b>Note :-</b></font>
							For the following atms CBR data entry has been done .You cannot reasign atm officer .</span>                         
                            <asp:GridView ID="GridViewAtm" runat="server"   CssClass="normalTextSmaller"   AutoGenerateColumns="false">
                            <HeaderStyle  CssClass="grid-header"  Font-Bold="true" />
                          
                            <Columns>
                            <asp:BoundField HeaderText="ATM Number" DataField="atmnumber"   >
                               <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:BoundField>                       
                            <asp:BoundField HeaderText="CBR Type" DataField="cbrtype"  > 
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"  />
                            </asp:BoundField>                        
                            </Columns>
                         
                            </asp:GridView>
                       </div>
                                 </td>	
         </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
