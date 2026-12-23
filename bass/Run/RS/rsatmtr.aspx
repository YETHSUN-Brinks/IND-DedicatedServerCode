<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.rsatmtr" CodeFile="rsatmtr.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;RouteSheet&nbsp;<img
                alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Vehicle
                    BreakDown </font></font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language="javascript">
		function CheckAll(){		
			if(document.all.ctl00_CPH2_chkall.checked == true){
					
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
		function ValidationCheck(){
		var ddl=document.getElementById('<%=ddlrunno.ClientID%>');
		var ddlreason=document.getElementById('<%=ddlreasons.ClientID%>');
		var ddlreasons=document.getElementById('<%=ddlreason.ClientID%>');
		
		
		
			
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
					if(ddl.value==0 )
			        {
				    alert("Please Select Run no");
			        ddl.focus()
			        return false;
				    }
				    else
				    {
				        if(ddlreason.value==0 )
			            {
				        alert("Please Select Reason");
			            ddlreason.focus();
			            return false;
				        }
				        else
				        {
				            if(ddlreasons.value==0 )
			                {
				            alert("Please Select Transfer Reason");
			                ddlreasons.focus();
			                return false;
				            }
				            else
				            {
				            return true;
				            }
				        }
				    }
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
			
		function CheckAllStop(){		
			if(document.all.ctl00_CPH2_cbstop.checked == true){
					//alert(document.all.ctl00_CPH2_countrouter.value)					
					for(i=0; i<document.all.ctl00_CPH2_hidstop.value; i++){
						eval("document.all.ctl00_CPH2_cblstop_"+i+".checked=true;")
					}	
				}
				else{
					for(i=0; i<document.all.ctl00_CPH2_countatm.value; i++){
						eval("document.all.ctl00_CPH2_cblstop_"+i+".checked=false;")
					}	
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
                <asp:Label ID="lbltitle" Text="You are transfering Atm(s) to another Run" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 23px">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top" style="height: 23px">
                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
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
                            <asp:CheckBoxList ID="cblatmid" runat="server" DataTextField="atmnumber" DataValueField="dailyrunatmid"
                                CssClass="normalTextSmaller" RepeatDirection="Vertical" RepeatColumns="5">
                            </asp:CheckBoxList>
                            <input type="hidden" id="countatm" runat="server">
                        </td>
                        <td>
                            <asp:CheckBox runat="server" ID="chkall" Text="Select All" onClick="CheckAll()" CssClass="normalTextSmallerBold">
                            </asp:CheckBox>
                        </td>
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
                            <asp:CheckBoxList ID="cblstop" runat="server" DataTextField="atmnumber" DataValueField="dailyrunatmid"
                                CssClass="normalTextSmaller" RepeatDirection="Vertical" RepeatColumns="5">
                            </asp:CheckBoxList>
                            <input type="hidden" id="hidstop" runat="server" name="Hidden1">
                        </td>
                        <td>
                            <asp:CheckBox runat="server" ID="cbstop" Text="Select All" onClick="CheckAllStop()"
                                CssClass="normalTextSmallerBold"></asp:CheckBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 21px" valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">To Run No<font color="red"> <b>*</b></font></span></td>
            <td style="height: 21px" valign="top">
                <asp:DropDownList ID="ddlrunno" DataTextField="runno" DataValueField="dailyrunid"
                    runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Reason<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList AutoPostBack="True" ID="ddlreasons" DataTextField="rejectedreason"
                    DataValueField="rejectedreasonid" runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/atm/ATMREJREASON/atmRejReason.aspx?flg=3&amp;su=')">
                    <img alt="Add New Reason" src="../../images/new.gif" border="0"></a>
                
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Transfer Reason<font color="red"> <b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlreason" DataTextField="rejectedreason" DataValueField="rejectedreasonid"
                    runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp;
              
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" bgcolor="#eeeeee">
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
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" onclick="return ValidationCheck();"
                                value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" runat="server" accesskey="e" type="submit" onclick="return ValidationCheck();"
                                value="Submit &amp; Exit" name="lbSave">
                        </td>
                        <td width="50%">
                            <input id="btnclose" accesskey="c" type="button" value="Cancel" name="lbSave" runat="server"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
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
