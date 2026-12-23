<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.trupdateatm" CodeFile="trupdateatm.aspx.vb"   MasterPageFile="~/MPBASSMain.master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %> 
<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="C1">
    &nbsp;&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Branch
										</font></font>

</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <script language ="javascript" >
function DateBetween(ObjSecDt,ObjSecTm ,ObjThrdDt,ObjThrdTm,ObjFirstDt,ObjFirstTm){

if(TestString(ObjFirstTm.value)==false)
    {
    alert("Please Enter a Proper  Time");
    ObjFirstTm.focus();
    return false;
    }
	if((ObjFirstDt.value != "") && (ObjFirstTm.value != "")){
	
	
	// alert(ObjFirstDt +"::"+ ObjFirstTm.value +"::"+ ObjSecDt +"::"+ObjSecTm +"::"+ ObjThrdDt +"::"+ObjThrdTm)
	    var objDate=ObjFirstDt;					
		var objtime=ObjFirstTm.value;						
		var objsDate=objDate.split('/');
		var objsTime=objtime.split(':');
		var objmyDate=new Date(objsDate[2],(objsDate[1]-1),objsDate[0])			
		objmyDate.setHours(objsTime[0],objsTime[1]);
		var txtDate=ObjSecDt;
		var txttime=ObjSecTm;
		var sDate=txtDate.split('/');
		var sTime=txttime.split(':');
		var myDate=new Date(sDate[2],(sDate[1]-1),sDate[0])
		myDate.setHours(sTime[0],sTime[1]);
		
		var txtDate1=ObjThrdDt;
		var txttime1=ObjThrdTm;
		var sDate1=txtDate1.split('/');
		var sTime1=txttime1.split(':');
		var myDate1=new Date(sDate1[2],(sDate1[1]-1),sDate1[0])			
		myDate1.setHours(sTime1[0],sTime1[1]);
		
		
		if(objmyDate < myDate )
			{
				
				alert(" Date And Time should not be Smaller than " + ObjSecDt+ " " + ObjSecTm );
				return false;
			}		
					
		}	
	
	}
</script>
<script language="javascript" type="text/javascript">
    function closepopup() {
        $find('ConfirmationMessageBox').hide();
    }
    </script> 
    <asp:HiddenField ID="hiddenpopup" runat="server" />
    <div id="ConfirmationMessageBoxPanel" > 
        <ajax:ModalPopupExtender ID="ConfirmationMessageBox" runat="server" TargetControlID="hiddenpopup" 
            PopupControlID="pnlpopup" CancelControlID="btnNo" >
        </ajax:ModalPopupExtender>
             
        <asp:Panel ID="pnlpopup" runat="server" BackColor="#eeeeee" Height="112px" Width="400px" Style="display: none; margin-top:-130px; margin-left:530px;">
            
            <table width="100%" style="border: Solid 2px #117fc0; width: 100%; height: 100%"
                cellpadding="0" cellspacing="0">
                <tr style=" background-color:#0066cc; background-image: url(~/Images/header.gif)">
                    <td colspan="2" style="height: 10%; color: Black; font-weight: bold; padding: 3px; font-size: medium ;
                        font-family: Calibri" align="Left">
                        <%--<b>Confirmation</b>--%>
                        <asp:Label ID="lblConfirmationMsg" runat="server" Text="" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="left" style="padding: 5px; font-family: Calibri">
                        <asp:Label ID="Label1" runat="server" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td align="right" style="padding-right: 1px;">
                        <%--<asp:ImageButton ID="btnYes" OnClick="btnYes_Click" runat="server" ImageUrl="~/Images/btnyes.jpg" />
                        <asp:ImageButton ID="btnNo" runat="server" ImageUrl="~/Images/btnNo.jpg" />--%>
                        <asp:Button ID="btnYes"  runat ="server" Text="Yes" />
                        <asp:Button ID="btnNo" runat ="server" Text ="No" />
                    </td>
                </tr>
               
            </table>
           
        </asp:Panel>

    </div> 

    <table class="tan-border" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" width="100%">
                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Branch / Run No</span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                            <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                    ID="lblshiftid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Atm Officer 1 </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:CheckBox ID="CBMH1" runat="server" CssClass="normalTextSmallerBold" Enabled="False" Text="MH"></asp:CheckBox>
                            <asp:CheckBox ID="CBSNG1" runat="server" CssClass="normalTextSmallerBold"  Enabled="False" Text="S&amp;G"></asp:CheckBox>
                            <asp:CheckBox ID="CBMANUAL1" runat="server" CssClass="normalTextSmallerBold" Enabled="False" Text="Fixed"></asp:CheckBox>
                            <asp:CheckBox ID="CBPERTO1" runat="server" CssClass="normalTextSmallerBold" Enabled="False" Text="Perto"></asp:CheckBox>
                        </td>

                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Atm Officer 2 </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblatmoff2" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:CheckBox ID="CBMH2" runat="server" CssClass="normalTextSmallerBold" Enabled="False" Text="MH"></asp:CheckBox>
                            <asp:CheckBox ID="CBSNG2" runat="server" CssClass="normalTextSmallerBold" Enabled="False" Text="S&amp;G"></asp:CheckBox>
                            <asp:CheckBox ID="CBMANUAL2" runat="server"  CssClass="normalTextSmallerBold" Enabled="False" Text="Fixed"></asp:CheckBox>
                            <asp:CheckBox ID="CBPERTO2" runat="server"  CssClass="normalTextSmallerBold" Enabled="False" Text="Perto"></asp:CheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Start Date - Start Time </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblsd" runat="server" CssClass="normalTextSmallerBold" Visible="True"></asp:Label>
                            <span class="normalTextSmallerBold">-</span>
                            <asp:Label ID="lblst" runat="server" CssClass="normalTextSmallerBold" Visible="True"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Stop Date - Stop Time </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lbled" runat="server" CssClass="normalTextSmallerBold" Visible="True"></asp:Label>
                            <span class="normalTextSmallerBold">-</span>
                            <asp:Label ID="lblet" runat="server" CssClass="normalTextSmallerBold" Visible="True"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td bgcolor="#000000">
                <img height="0" src="../../images/0x0.gif" border="0"></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                <asp:DataGrid ID="dgatm" runat="server" AllowPaging="False" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None"
                    AutoGenerateColumns="False" ShowFooter="true" DataKeyField="atmid" EnableViewState="True"
                    HeaderStyle-BackColor="#eeeeee" Width="100%">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                    CommandName="atmnumber"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbatmid" CausesValidation="False" CommandName="atmnumber">
                                </asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>' Visible="True" />
                                <asp:Label ID="lblatmid1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmid")%>' Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible=false>
                            <HeaderStyle HorizontalAlign="Center" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lblocation" runat="server" Text='Location' CommandArgument="iblocation"
                                    CommandName="locationname"></asp:LinkButton>
                                <asp:ImageButton ID="iblocation" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lblocation" CausesValidation="False" CommandName="locationname">
                                </asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locationname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible=false>
                            <HeaderStyle HorizontalAlign="Center" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcash" runat="server" Text='Landmark' CommandArgument="ibcash"
                                    CommandName="landmarkname"></asp:LinkButton>
                                <asp:ImageButton ID="ibcash" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbcash" CausesValidation="False" CommandName="landmarkname">
                                </asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcash" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.landmarkname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible=false>
                            <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatus" runat="server" Text='KM' CommandArgument="ibstatus"
                                    CommandName="distkmfrombranch"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatus" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbstatus" CausesValidation="False" CommandName="distkmfrombranch">
                                </asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstatus" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.distkmfrombranch")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbservice" runat="server" Text='Service' CommandArgument="ibservice"
                                    CommandName="servicetypeid"></asp:LinkButton>
                                <asp:ImageButton ID="ibservice" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbservice" CausesValidation="False" CommandName="servicetypeid">
                                </asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblserviceid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetypeid")%>'
                                    Visible="False" />
                                <asp:Label ID="lblgrpid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicegroupid")%>'
                                    Visible="False" />
                                <asp:DropDownList ID="ddlservice" DataValueField="servicetypeid" DataTextField="servicetype"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbat" runat="server" Text='Arrival Time' CommandArgument="ibat"
                                    CommandName="arrivaltime"></asp:LinkButton>
                                <asp:ImageButton ID="ibat" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbat" CausesValidation="False" CommandName="arrivaltime">
                                </asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox ID="txtat" CssClass="fr4" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.arrivaltime")%>'>
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemTemplate>
                                <asp:Button ID="btnUpdate" CssClass="normaltextsmaller" Text='Update' runat="server"
                                    CommandName="Update"></asp:Button>

                                     <asp:Label ID="lblstoptypeid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stoptypeid")%>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid></td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td width="100%">
                <table width="100%" border="0">
                    <tr>
                        <td valign="top" align="right" width="25%">
                        </td>
                        <td valign="top" align="left" width="75%">
                            <input onclick="cancelme('../dr/drlist.aspx')" type="button" value="Cancel">
                            <asp:Button ID="btnsubmit" Text="Add More Atm" Visible='<%# Session("IsAddAtmAllowed")%>' runat="server"></asp:Button>
                            <asp:Button runat="server" ID="btnsumbitstops" Visible='<%# Session("IsAddStopAllowed")%>'  Text="Add More Stops" AccessKey="S"></asp:Button>
                            <asp:Button ID="btnaddallatm" runat="server" Visible="False" Text="Update All Atm"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
