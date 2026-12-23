<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.trupdatestops" CodeFile="trupdatestops.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<asp:Content runat=server ContentPlaceHolderID=CPH1 ID="c1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master 
										Run&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Mr 
											UpdateStops </font></font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
<script language =javascript >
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
		
		
		if(objmyDate < myDate  )
			{
				
				alert(" Date And Time should not be smaller than " + ObjSecDt+ " " +ObjSecTm);
				return false;
			}		
					
		}	
	
	}
</script>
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
                            <span class="normalTextSmallerBold">BRANCH </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Master Run No </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                    ID="lblshiftid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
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
                <asp:DataGrid ID="dgupdatestops" runat="server" AllowPaging="False" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None"
                    AutoGenerateColumns="False" ShowFooter="true" EnableViewState="True" DataKeyField="stopid"
                    HeaderStyle-BackColor="#eeeeee" Width="100%">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                    <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="25%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="300" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstopname" runat="server" Text="Stop ID" OnClick="SortMe" CommandArgument="stopname"
                                    CommandName="stopname"></asp:LinkButton>
                                <asp:ImageButton ID="stopname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="stopname" CausesValidation="False" CommandName="stopname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(container,"DataItem.stopname")%>'                                
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="230px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="230px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Stop Name" OnClick="SortMe" CommandArgument="stopdesc"
                                    CommandName="stopdesc" ID="Linkbutton1"></asp:LinkButton>
                                <asp:ImageButton ID="stopdesc" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="stopdesc" CausesValidation="False" CommandName="stopdesc"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.stopdesc")%>'
                                    CssClass="normaltextsmaller" ID="Label1">
                                </asp:Label>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.srvicetypeid")%>'
                                    Visible="False" ID="lblsrvicetypeid">
                                </asp:Label>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.masterruncitid")%>'
                                    Visible="False" ID="lblmasterruncitid">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible=false>
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Land Mark" OnClick="SortMe" CommandArgument="landmarkname"
                                    CommandName="landmarkname" ID="Linkbutton3"></asp:LinkButton>
                                <asp:ImageButton ID="landmarkname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="landmarkname" CausesValidation="False" CommandName="landmarkname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.landmarkname")%>'
                                    CssClass="normaltextsmaller" ID="Label3">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible=false>
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="City" OnClick="SortMe" CommandArgument="cityname"
                                    CommandName="cityname" ID="Linkbutton4"></asp:LinkButton>
                                <asp:ImageButton ID="cityname" runat="server" AlternateText="Sort" ImageUrl="../../Images/up.gif"
                                    Visible="false" CommandArgument="cityname" CausesValidation="False" CommandName="cityname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.cityname")%>'
                                    CssClass="normaltextsmaller" ID="Label4">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible=false>
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="KM" OnClick="SortMe" CommandArgument="distencekm"
                                    CommandName="distencekm" ID="Linkbutton5"></asp:LinkButton>
                                <asp:ImageButton ID="distencekm" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="distencekm" CausesValidation="False" CommandName="distencekm"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.distencekm")%>'
                                    ID="Label5" CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Service type" OnClick="SortMe" CommandArgument="servicetype"
                                    CommandName="servicetype" ID="Linkbutton6"></asp:LinkButton>
                                <asp:ImageButton ID="servicetype" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="servicetype" CausesValidation="False" CommandName="servicetype"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%# DataBinder.Eval(container,"DataItem.srvicetypeid")%>'
                                    CssClass="normaltextsmaller" Visible="False">
                                </asp:Label>
                                <asp:Label ID="lblgrpid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicegroupid")%>'
                                    Visible="False" />
                                <asp:DropDownList runat="server" ID="ddlservicetype" DataTextField="servicetype"
                                    DataValueField="servicetypeid">
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Arrival Time" ID="Linkbutton7"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" ID="txtat" Text='<%#DataBinder.Eval(container,"DataItem.arrivaltime")%>'>
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Update" ID="Linkbutton8"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Button runat="server" Text="Update" ID="btnupdate" CommandName="Update"></asp:Button>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid></td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="left" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="100%">
                <table width="100%" border="0">
                    <tr>
                        <td valign="top" align="right" width="20%">
                        </td>
                        <td valign="top" align="left" width="55%">
                            <input onclick="cancelme('../dr/drlist.aspx')" type="button" value="Cancel" accesskey="C">
                            <asp:Button ID="btnsubmitatm" Text="Add More Atm" runat="server" Visible='<%# Session("IsAddAtmAllowed")%>' AccessKey="A"></asp:Button>
                            <asp:Button runat="server" ID="btnsumbitstops"  Text="Add More Stops" Visible='<%# Session("IsAddStopAllowed")%>' AccessKey="S"></asp:Button>
                            <asp:HiddenField ID="HdnBranchid" Value="0" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Cancel: <b>ALT+C ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Add ATM : <b>ALT+A</b></span>&nbsp;<span class="normalTextsmaller">Add
                        STop : <b>ALT+S</b></span></td>
        </tr>
    </table>
</asp:Content>
