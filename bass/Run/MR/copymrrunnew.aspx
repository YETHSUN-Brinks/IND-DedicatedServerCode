<%@ Page Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true" CodeFile="copymrrunnew.aspx.vb" Inherits="Run_MR_copymrrunnew" title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
    <script language="javascript">
			function CheckAll(){
			    var dayName = new String(document.getElementById("ctl00_CPH2_txtdvno").value);
			    if (document.all.ctl00_CPH2_chckselall.checked==true){
				
					for(i=1; i<=7; i++){
					
					var objname="ctl00_CPH2_lblcheck"+i;
					       					
						if(eval("document.all.ctl00_CPH2_daycheck"+i)){
						      
						
							eval("document.all.ctl00_CPH2_daycheck"+i+".checked=true;")
						}												
						if(document.getElementById(objname)){						
							eval("ctl00_CPH2_lblcheck"+i+".innerHTML='"+i+dayName+"'")
						}						
					}
				}
				else{
					for(i=1; i<=7; i++){
									
					var objname="ctl00_CPH2_lblcheck"+i								
						if(eval("document.all.ctl00_CPH2_daycheck"+i)){
						    eval("document.all.ctl00_CPH2_daycheck"+i+".checked=false;")
						}
						if(document.getElementById(objname)){				
							if(document.getElementById(objname)){						
								eval("ctl00_CPH2_lblcheck"+i+".innerHTML=''")
							}	
						}
					}
				}
			}
			function CheckOne(){


			    var dayName = new String(document.getElementById("ctl00_CPH2_txtdvno").value)
			   			
			
				for(i=1; i<=7; i++){	
						
					var objname="ctl00_CPH2_daycheck"+i
					
					var objlbl="ctl00_CPH2_lblcheck"+i
					
					if(document.getElementById(objname)){
					
					
						if (eval("document.all."+objname+".checked==true")){
						    					     
						  	document.getElementById(objlbl).innerHTML=i + dayName
						}
						if (eval("document.all."+objname+".checked==false")){
													
							document.getElementById(objlbl).innerHTML=''
						}
					}																	
				}		
			}
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td valign="top" width="70%">
                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lbltitle" runat="server" Text="Master Run Info"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" OnSelectedIndexChanged="changebranch" CssClass="fr2" AutoPostBack=true DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>&nbsp;&nbsp; 
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Copy From Master Run<font color="red"> <b>*</b></font></span></td>
                        <td valign="top" bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlmasterrun" runat="server" DataTextField="runno" AutoPostBack=true DataValueField="masterrunid"
                                CssClass="fr2">
                            </asp:DropDownList>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="30%">
                            <asp:Label CssClass="normalTextSmallerBold" runat="server" ID="lbldow"> Day of Week</asp:Label></td>
                        <td valign="top">
                            <table width="100%">
                                <tr>
                                    <td valign="top" align="left" width="25%">
                                        <asp:CheckBox ID="chckselall" Text="Select All" onClick="CheckAll()" Visible="False"
                                            CssClass="normalTextSmallerBold" runat="server"></asp:CheckBox>
                                    </td>
                                    <td valign="top" align="left" width="70%">
                                        <asp:Label ID="lblselall" runat="server" Visible="False" CssClass="normalTextSmallerBold"
                                            Text="New Master Run"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <!--<div id=divlbl></div>-->
                                        <asp:CheckBox ID="daycheck1" runat="server" onClick="CheckOne()" CssClass="normalTextSmallerBold"
                                            Visible="False" Text="MON"></asp:CheckBox>
                                    </td>
                                    <td valign="top">
                                        <asp:Label CssClass="normalTextSmallerBold" ID="lblcheck1" runat="server" Visible="False"></asp:Label>
                                    </td>
                                    <tr>
                                        <td valign="top">
                                            <asp:CheckBox ID="daycheck2" runat="server" onClick="CheckOne()" Visible="False"
                                                CssClass="normalTextSmallerBold" Text="TUE"></asp:CheckBox>
                                        </td>
                                        <td valign="top">
                                            <asp:Label CssClass="normalTextSmallerBold" ID="lblcheck2" runat="server" Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:CheckBox ID="daycheck3" runat="server" onClick="CheckOne()" Visible="False"
                                            CssClass="normalTextSmallerBold" Text="WED"></asp:CheckBox>
                                    </td>
                                    <td colspan="2" valign="top">
                                        <asp:Label CssClass="normalTextSmallerBold" ID="lblcheck3" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:CheckBox ID="daycheck4" runat="server" onClick="CheckOne()" Visible="False"
                                            CssClass="normalTextSmallerBold" Text="THU"></asp:CheckBox>
                                    </td>
                                    <td valign="top">
                                        <asp:Label CssClass="normalTextSmallerBold" ID="lblcheck4" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:CheckBox ID="daycheck5" runat="server" onClick="CheckOne()" Visible="False"
                                            CssClass="normalTextSmallerBold" Text="FRI"></asp:CheckBox>
                                    </td>
                                    <td valign="top">
                                        <asp:Label CssClass="normalTextSmallerBold" ID="lblcheck5" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:CheckBox ID="daycheck6" runat="server" onClick="CheckOne()" Visible="False"
                                            CssClass="normalTextSmallerBold" Text="SAT"></asp:CheckBox>
                                    </td>
                                    <td valign="top">
                                        <asp:Label CssClass="normalTextSmallerBold" ID="lblcheck6" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:CheckBox ID="daycheck7" runat="server" onClick="CheckOne()" Visible="False"
                                            CssClass="normalTextSmallerBold" Text="SUN"></asp:CheckBox>
                                    </td>
                                    <td valign="top">
                                        <asp:Label CssClass="normalTextSmallerBold" ID="lblcheck7" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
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
                                EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                                DisplayMode="BulletList"></asp:ValidationSummary>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <font color="red">
                                <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                                    Visible="False"></asp:Label></font></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <font color="red">
                                <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                                    Visible="False"></asp:Label></font></td>
                    </tr>
                </table>
            </td>
            <td valign="top" width="35%" bgcolor="#eeeeee" colspan="" rowspan="">
                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lblatminfo" runat="server" Text=" Master Run Info"></asp:Label>
                            <input type="hidden" id="txtdvno" runat="server" /></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="30%">
                            <asp:Label ID="Label3" runat="server" CssClass="normalTextBigBold" Text="Shift&#9;:"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtshift" runat="server" CssClass="normalTextBigBold"></asp:Label>
                            <input type="hidden" runat="server" id="routeid">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="30%">
                            <asp:Label ID="Label6" runat="server" CssClass="normalTextBigBold" Text="Route :"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtroute" runat="server" CssClass="normalTextBigBold"></asp:Label>
                            <input type="hidden" runat="server" id="shiftid">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="30%">
                            <asp:Label ID="lbltimezone" runat="server" CssClass="normalTextBigBold" Text="Time Zone&#9;:"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txttimezone" runat="server" CssClass="normalTextBigBold"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblstarttime" runat="server" CssClass="normalTextBigBold" Text="Start Time :"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtstarttime" runat="server" CssClass="normalTextBigBold"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="Label2" runat="server" CssClass="normalTextBigBold" Text="Stops Time :"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtstoptime" runat="server" CssClass="normalTextBigBold"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblesgrop" runat="server" CssClass="normalTextBigBold" Text="Esscalation :"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtesctrop" runat="server" CssClass="normalTextBigBold"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblvehicle" runat="server" CssClass="normalTextBigBold" Text="Vehicle :"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtvehicle" runat="server" CssClass="normalTextBigBold"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextBigBold" Text="Atm Off 1 :"></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtatmoff1" runat="server" CssClass="normalTextBigBold"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblatmoff2" runat="server" CssClass="normalTextBigBold" Text="Atm Off 2 : "></asp:Label></td>
                        <td valign="top">
                            <asp:Label ID="txtatmoff2" runat="server" CssClass="normalTextBigBold"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="20%">
                        </td>
                        <td valign="top" align="right" width="8%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" accesskey="s" runat="server">
                        </td>
                        <td>
                            <input id="lbsubex" type="submit" value="Submit & Exit" accesskey="e" runat="server"></td>
                       <td vAlign="top" align="left" width="10%">
                       <input accessKey="c" type="button"   runat =server id=btnclose value="Cancel">
                       </td> 
                        <td width="57%">
                        </td>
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="2" width="100%">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>

</asp:Content>

