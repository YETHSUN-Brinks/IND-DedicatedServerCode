<%@ Page Language="vb" AutoEventWireup="false"   Inherits="BASS.ChangeRS" CodeFile="RSChangeservice.aspx.vb" %>

<html>
<head>
    <title>RouteSheet Change Service</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link href="../../css/styles.css" type="text/css" rel="stylesheet">



    <script language="javascript" type="text/javascript">
    function serviceupdate(ddl,service,check)
    {
        //alert(ddl.value+" "+service);
        if (ddl.value != service)
        {
            check.checked = true;
            
        }
        else
         {
            check.checked = false;
            
        }
    }
    function gettimevalidate(starttime,endtime,at,dt,name){
       var at1 = document.getElementById(at);
       var dt1 = document.getElementById(dt);
       //alert(at1.value);
		if (gettimeval(at1.value) > gettimeval(endtime) || gettimeval(at1.value) < gettimeval(starttime))
		{	
			alert("Arrival time should between " + starttime + " and " + endtime);
			return false;
		}
		else if (gettimeval(dt1.value) > gettimeval(endtime) || gettimeval(dt1.value) < gettimeval(starttime))
		{
		    alert("Departure time should between " + starttime + " and " + endtime);
			return false;
		}
		else if (gettimeval(at1.value) >= gettimeval(dt1.value))
		{
		    alert("Departure time should be greater than arrival time");
		    return false;
		}
		else
		{
		    return true;
		}
	}
	
	function gettimeval(objtime)
	{
	var stringArray = new Array();
	stringArray = objtime.split(':');
	var hrs = stringArray[0];
	var min = stringArray[1];
	var totalmin = Math.abs(hrs)*60 + Math.abs(min);
	
	return totalmin;
}

//function OpenDataEntryWindow(did, br) {
//    window.open("../hr/edithrdetail.aspx?flg=2&chg=1&id=" + did + "&br=" + br, '', 'top=50,left=10,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=1000,height=600;');
//    return false;
//}

function OpenDataEntryWindow(did, br) {
    var width = 1200;
    var height = 800;
   var left = parseInt((screen.availWidth / 2) - (width / 2));
    var top = parseInt((screen.availHeight / 2) - (height / 2));
    window.open("../hr/edithrdetail.aspx?flg=2&chg=1&id=" + did + "&br=" + br, '', 'top='+ top +',left=' + left + ',toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=1000,height=600;');
   return false;
}




function changeindex() {


//    var ddlservice1 = document.getElementById("ddlservice");
//    if (ddlservice1[ddlservice1.selectedIndex].value == 159) 
//    {

//        document.getElementById("txtswap").value = 0;
//        document.getElementById("txtrepl").value = 0;

//        document.getElementById("txtswap").disabled = true;
//        document.getElementById("txtrepl").disabled = true;
//    }
//    else
//     {

//         document.getElementById("txtswap").disabled = false;
//         document.getElementById("txtrepl").disabled = false;
//    
//    }


 }




    </script>

</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="Form1" method="post" runat="server">
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
            <tr>
                <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td valign="top">
                    <table cellspacing="2" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td class="smlheading" valign="top" width="15%">
                                Run Date<font color="red"><b>*</b></font></td>
                            <td class="smlheading" valign="top" width="10%">
                                Branch<font color="red"><b>*</b></font></td>
                            <td class="smlheading" valign="top" width="15%">
                                Run No</td>
                            <td class="smlheading" valign="top" width="4%">
                            </td>
                            <td>
                                <asp:Label ID="lblsearch" runat="server" Width="88px" Visible="False"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="15%">
                                <asp:TextBox ID="txtrundate" runat="server" Width="80%" CssClass="fr2"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                    ControlToValidate="txtrundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                    ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                                </asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtrundate" ErrorMessage=" Please enter date" Display="dynamic">
                                </asp:RequiredFieldValidator>
                            </td>
                            <td class="smlheading" valign="top" width="10%">
                                <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" DataValueField="branchid"
                                    CssClass="fr2" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:RangeValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="ddlbranch" MaximumValue="99999999" MinimumValue="1" Type="Integer"
                                    ErrorMessage=" Please select Branch" Display="dynamic">
                                </asp:RangeValidator>
                            </td>
                            <td class="smlheading" valign="top" width="15%">
                                <asp:TextBox ID="txtrunno" runat="server" Visible="False" CssClass="fr2"></asp:TextBox>
                                <asp:DropDownList runat="server" ID="ddlrouteno" EnableViewState="True" CssClass="fr2"
                                    DataTextField="runno" DataValueField="runno">
                                </asp:DropDownList>
                            </td>
                            <td class="smlheading" valign="top" width="4%">
                                <asp:DropDownList ID="ddltype" Visible="False" runat="server" CssClass="fr2">
                                    <asp:ListItem Value="1">ATM</asp:ListItem>
                                    <asp:ListItem Value="2">CIT</asp:ListItem>
                                    <asp:ListItem Value="3">D & J</asp:ListItem>
                                    <asp:ListItem Value="4">G & S</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>
                                <asp:ImageButton ID="ibsearch" runat="server" ImageUrl="../../Images/search1.gif"
                                    AccessKey="s"></asp:ImageButton>&nbsp;&nbsp;
                                <asp:Button ID="homelink" CausesValidation="false" Text="Home Page" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left">
                    <table cellspacing="2" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td valign="top" bgcolor="#117fc0" width="100%" colspan="3">
                                <table bgcolor="#117fc0" class="tableheaderText" border="0" width="100%" cellpadding="0"
                                    cellspacing="0">
                                    <tr>
                                        <td align="left" width="75%">
                                            <asp:Label ID="Label13" Text="Routesheet Header Details" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td width="40%">
                                <div id="Div1" runat="server" style="overflow: auto; height: 180px; border-right: black 1px solid;
                                    border-top: black 1px solid; border-left: black 1px solid; width: 100%; border-bottom: black 1px solid;">
                                    <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                        <tr>
                                            <td valign="top">
                                                <asp:Label ID="lbldid" Visible="false" runat="server"></asp:Label>
                                                <asp:Label ID="lblstime" Visible="false" runat="server"></asp:Label>
                                                <asp:Label ID="lbletime" Visible="false" runat="server"></asp:Label>
                                                <asp:DataList ID="dlbc" Width="100%" BorderColor="#ffffff" Font-Names="verdana" CellSpacing="0"
                                                    CellPadding="2" BorderStyle="None" ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee"
                                                    HeaderStyle-ForeColor="#ffffff" runat="server" DataKeyField="dailyrunid">
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderTemplate>
                                                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                            <tr>
                                                                <td width="3%">                                                                    
                                                                    <%--<asp:ImageButton ID="ImgBtnAdd" runat="server" AlternateText="Add Records" ImageUrl="../../images/plus.gif"
                                                                        Visible="True" CommandArgument="ibAdd" CausesValidation="False" CommandName="ImgAdd"
                                                                        OnClick="SortMe"></asp:ImageButton>--%>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                                                        CommandName="BranchName" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="BranchName"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="7%">
                                                                    <asp:LinkButton ID="LinkButton1" runat="server" Text='Run No' CommandArgument="ibrundate"
                                                                        CommandName="rundate" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibrundate" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="ibrundate" CausesValidation="False" CommandName="runno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="lbsttime" runat="server" Text='Run Date' CommandArgument="ibsttime"
                                                                        OnClick="SortMe" CommandName="starttime"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibsttime" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibsttime" CausesValidation="False" CommandName="rundate"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="lbvehiclenio" runat="server" Text='Vehicle No' CommandArgument="ibvehicleno"
                                                                        OnClick="SortMe" CommandName="vehicleno"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibvehicleno" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibvehicleno" CausesValidation="False" CommandName="vehicleno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="LinkButton2" runat="server" Text='Start Time' CommandArgument="ibvehicleno"
                                                                        OnClick="SortMe" CommandName="vehicleno"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ImageButton1" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibvehicleno" CausesValidation="False" CommandName="vehicleno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="LinkButton3" runat="server" Text='End Time' CommandArgument="ibvehicleno"
                                                                        OnClick="SortMe" CommandName="vehicleno"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ImageButton2" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibvehicleno" CausesValidation="False" CommandName="vehicleno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="LinkButton4" runat="server" Text='Start KM' CommandArgument="ibvehicleno"
                                                                        OnClick="SortMe" CommandName="vehicleno"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ImageButton3" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibvehicleno" CausesValidation="False" CommandName="vehicleno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="LinkButton5" runat="server" Text='End KM' CommandArgument="ibvehicleno"
                                                                        OnClick="SortMe" CommandName="vehicleno"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ImageButton4" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibvehicleno" CausesValidation="False" CommandName="vehicleno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="LinkButton6" runat="server" Text='Atm Officer1' CommandArgument="ibvehicleno"
                                                                        OnClick="SortMe" CommandName="vehicleno"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ImageButton5" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibvehicleno" CausesValidation="False" CommandName="vehicleno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%">
                                                                    <asp:LinkButton ID="LinkButton7" runat="server" Text='Atm Officer2' CommandArgument="ibvehicleno"
                                                                        OnClick="SortMe" CommandName="vehicleno"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ImageButton6" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibvehicleno" CausesValidation="False" CommandName="vehicleno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                                            <tr>
                                                                <td  valign="top" width="3%"> 
                                                                    <%--<asp:Button ID="BtnAdd"  runat="server" Text="Add" />--%>
                                                                    <asp:ImageButton ID="ImgBtnAdd" Visible='<%# Session("IsAddAllowed")%>' runat="server" ImageUrl="~/Images/plus.gif" />
                                                                </td>
                                                                <td width="10%" valign="top">
                                                                    <asp:Label ID="lbldailyrunid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunid")%>'>
                                                                    </asp:Label>
                                                                    <asp:Label ID="lblisclose" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isclose")%>'
                                                                        Visible="False" />
                                                                    <asp:Label ID="lblatmoff" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmofficer1empid")%>'
                                                                        Visible="false" />
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.branchid")%>'
                                                                        ID="lblbranchid"></asp:Label>
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.rundate")%>'
                                                                        ID="lblrundate"></asp:Label>
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.shiftid")%>'
                                                                        ID="lblshiftid"></asp:Label>
                                                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" runat="server" Visible="true"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="7%" align="left">
                                                                    <asp:LinkButton Visible="True" ID="lbrun" CausesValidation="false" CssClass="normalTextSmaller"
                                                                        runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>' CommandName='ShowForm'></asp:LinkButton>
                                                                    <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.rundate")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.rundate"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.vehicleno")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="lblstime" CssClass="normalTextSmaller" runat="server" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.starttime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="lbletime" CssClass="normalTextSmaller" runat="server" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.endtime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.kmout")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label8" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.kmin")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label9" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.fname")%>'></asp:Label>
                                                                    <asp:Label ID="Label10" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.lname")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label11" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2fname")%>'></asp:Label>
                                                                    <asp:Label ID="Label12" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2lname")%>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                    <SelectedItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                                            <tr>
                                                                <td width="10%" valign="top">
                                                                    <asp:Label ID="lbldailyrunid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunid")%>'>
                                                                    </asp:Label>
                                                                    <asp:Label ID="lblisclose" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isclose")%>'
                                                                        Visible="False" />
                                                                    <asp:Label ID="lblatmoff" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmofficer1empid")%>'
                                                                        Visible="false" />
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.branchid")%>'
                                                                        ID="lblbranchid"></asp:Label>
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.rundate")%>'
                                                                        ID="lblrundate"></asp:Label>
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.shiftid")%>'
                                                                        ID="lblshiftid"></asp:Label>
                                                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" runat="server" Visible="true"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:LinkButton Visible="True" ID="lbrun" CausesValidation="false" CssClass="normalTextSmaller"
                                                                        runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>' CommandName='ShowForm'></asp:LinkButton>
                                                                    <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.rundate")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.rundate"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.vehicleno")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.starttime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.endtime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.kmout")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label8" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.kmin")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label9" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.fname")%>'></asp:Label>
                                                                    <asp:Label ID="Label10" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.lname")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                    <asp:Label ID="Label11" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2fname")%>'></asp:Label>
                                                                    <asp:Label ID="Label12" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2lname")%>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </SelectedItemTemplate>
                                                </asp:DataList>
                                            </td>
                                        </tr>
                                        <tr>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" bgcolor="#117fc0" width="100%" colspan="3">
                                <table bgcolor="#117fc0" class="tableheaderText" border="0" width="100%" cellpadding="0"
                                    cellspacing="0">
                                    <tr>
                                        <td align="left" width="75%">
                                            <asp:Label ID="lbltitle" Text="Atm/Stop Details" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3" width="100%" valign="top">
                                <div id="drpt" runat="server" style="overflow: auto; height: 250px; border-right: black 1px solid;
                                    border-top: black 1px solid; border-left: black 1px solid; width: 100%; border-bottom: black 1px solid;">
                                    <table cellspacing="0" border="0" cellpadding="0" width="100%">
                                        <tr>
                                            <td>
                                                <asp:Panel ID="pnlrpt" runat="server">
                                                    <asp:Label ID="lblindex" runat="server" Visible="false"></asp:Label>
                                                    <asp:Repeater ID="repeter" runat="server"  >
                                                        <HeaderTemplate>
                                                            <table cellspacing="0" border="0" cellpadding="0" width="100%">
                                                                <tr>
                                                                    <td valign="top" bgcolor="#eeeeee" align="left" width="8%">
                                                                        <span class="normalTextSmallerBold">Atm/Stop ID </span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="left" width="6%">
                                                                        <span class="normalTextSmallerBold">KM</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="left" width="8%">
                                                                        <span class="normalTextSmallerBold">Arrival Time</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="left" width="10%">
                                                                        <span class="normalTextSmallerBold">Departure Time</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="center" width="20%">
                                                                        <span class="normalTextSmallerBold">Service Type</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="center" width="10%">
                                                                        <span class="normalTextSmallerBold">Liab amt</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="center" width="10%">
                                                                        <span class="normalTextSmallerBold">Swap amt/Qty</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="center" width="10%">
                                                                        <span class="normalTextSmallerBold">Repl amt/Parcel Val</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="center" width="10%">
                                                                        <span class="normalTextSmallerBold">Commodity</span>
                                                                    </td>
                                                                    <td valign="top" bgcolor="#eeeeee" align="center" width="8%">
                                                                        <span class="normalTextSmallerBold">Iscounted</span>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                                                <tr bgcolor='<%# DataBinder.Eval(Container.DataItem, "cl")%>' onmouseover="style.backgroundColor='#ffff33'"
                                                                    onmouseout="style.backgroundColor=''">
                                                                    <td valign="top" align="left" width="8%">
                                                                        <asp:CheckBox ID="isservicechange" Visible="false" EnableViewState="true" runat="server" />
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="lblano" Text='<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'></asp:Label>
                                                                        <asp:HiddenField ID="hdnisCBRExists" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "iscbrexists")%>' />
                                                                        <asp:HiddenField ID="hdnisblankcbr" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "isblankcbr")%>' />
                                                                        <asp:HiddenField ID="hdnoperator" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "operator")%>' />
                                                                        <asp:HiddenField ID="hdnioclexists" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "isIOCLexists")%>' />
                                                                        <asp:HiddenField ID="hdncbrrequired" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "iscbrrequired")%>' />
                                                                        <asp:HiddenField ID="hdnstoptypeid" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>' />
                                                                        <asp:HiddenField ID="hdnCRMOperator" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "CRM_Operator")%>' />
                                                                        <asp:HiddenField ID="hdnstoptype" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "stoptype")%>' />


                                                                    </td>
                                                                    <td valign="top" align="left" width="6%">
                                                                        <asp:TextBox runat="server" CssClass="normalTextSmaller" Width="80%" ID="txtkm" Text='<%# DataBinder.Eval(Container.DataItem, "km")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="Regularexpressionvalidator3" ControlToValidate="txtkm" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid KM" runat="server" MinimumValue="0" MaximumValue="99999999"
                                                                            Type="Integer"></asp:RangeValidator>
                                                                    </td>
                                                                    <td valign="top" align="left" width="8%">
                                                                        <asp:Label runat="server" Width="50%" CssClass="normalTextSmaller" ID="lblatime"
                                                                            Visible="false" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "arrivaltime"))%>'></asp:Label>
                                                                        <asp:TextBox runat="server" Width="50%" CssClass="normalTextSmaller" ID="txtatime"
                                                                            Text='<%# GetTime(DataBinder.Eval(Container.DataItem, "arrivaltime"))%>'></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtatime"
                                                                            CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Invalid time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                                                                            runat="server"></asp:RegularExpressionValidator>
                                                                    </td>
                                                                    <td valign="top" align="left" width="10%">
                                                                        <asp:Label runat="server" Width="50%" CssClass="normalTextSmaller" ID="lbldtime"
                                                                            Visible="false" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "departuretime"))%>'></asp:Label>
                                                                        <asp:TextBox runat="server" Width="50%" CssClass="normalTextSmaller" ID="txtdtime"
                                                                            Text='<%# GetTime(DataBinder.Eval(Container.DataItem, "departuretime"))%>'></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="Regularexpressionvalidator2" ControlToValidate="txtdtime"
                                                                            CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Invalid time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                                                                            runat="server"></asp:RegularExpressionValidator>
                                                                    </td>
                                                                    <td valign="top" align="left" width="20%">
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="lbservice" Visible="false"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "servicetypeid")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="lbservicegroupid" Visible="false"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "servicegroupid")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="dailyrunstopid" Visible="false"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "dailyrunatmid")%>'></asp:Label>
                                                                        <asp:DropDownList runat="server" CssClass="normalTextSmaller" DataValueField="servicetypeid"
                                                                            DataTextField="servicetype" Width="100%" ID="ddlservice" ClientIdMode="Static"   onchange="changeindex()" onselectedindexchanged="ddlservice_SelectedIndexChanged" AutoPostBack="true"    >
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtliab" 
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "atmamount")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvliab" ControlToValidate="txtliab" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="Double"></asp:RangeValidator>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtswap" ClientIdMode="Static"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "swapamount")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvswap" ControlToValidate="txtswap" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="Double"></asp:RangeValidator>
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtqty"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "quantity")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvqty" ControlToValidate="txtqty" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid Quantity" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999" Type="integer"></asp:RangeValidator>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtrepl" ClientIdMode="Static"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "repleamount")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvrepl" ControlToValidate="txtrepl" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="double"></asp:RangeValidator>
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtpval"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "parcelvalue")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvpval" ControlToValidate="txtpval" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="Double"></asp:RangeValidator>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblcomodity"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "comodityid")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblisamt"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "isamtrequired")%>'></asp:Label>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:DropDownList runat="server" Width="75%" CssClass="normalTextSmaller" DataValueField="comodityid"
                                                                            DataTextField="comodity" ID="ddlcomodity">
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td valign="top" align="center" width="8%">
                                                                        <asp:CheckBox runat="server" CssClass="normalTextSmaller" ID="chkiscounted" Checked='<%# DataBinder.Eval(Container.DataItem, "iscounted")%>'>
                                                                        </asp:CheckBox>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblflg"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "flg")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblcnt"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "iscounted")%>'></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </ItemTemplate>
                                                        <AlternatingItemTemplate>
                                                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                                                <tr bgcolor='<%# DataBinder.Eval(Container.DataItem, "cl")%>' onmouseover="style.backgroundColor='#ffff33'"
                                                                    onmouseout="style.backgroundColor=''">
                                                                    <td valign="top" align="left" width="8%">
                                                                        <asp:CheckBox ID="isservicechange" Visible="false" EnableViewState="true" runat="server" />
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="lblano" Text='<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'></asp:Label>
                                                                        <asp:HiddenField ID="hdnisCBRExists" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "iscbrexists")%>' />
                                                                        <asp:HiddenField ID="hdnisblankcbr" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "isblankcbr")%>' />
                                                                        <asp:HiddenField ID="hdnoperator" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "operator")%>' />
                                                                        <asp:HiddenField ID="hdnioclexists" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "isIOCLexists")%>' />
                                                                        <asp:HiddenField ID="hdncbrrequired" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "iscbrrequired")%>' />
                                                                        <asp:HiddenField ID="hdnstoptypeid" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>' />
                                                                        <asp:HiddenField ID="hdnCRMOperator" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "CRM_Operator")%>' />
                                                                        <asp:HiddenField ID="hdnstoptype" runat="server"   Value='<%# DataBinder.Eval(Container.DataItem, "stoptype")%>' />
                                                                        
                                                                    </td>
                                                                    <td valign="top" align="left" width="6%">
                                                                        <asp:TextBox runat="server" CssClass="normalTextSmaller" Width="80%" ID="txtkm" Text='<%# DataBinder.Eval(Container.DataItem, "km")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="Regularexpressionvalidator3" ControlToValidate="txtkm" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid KM" runat="server" MinimumValue="0" MaximumValue="99999999"
                                                                            Type="Integer"></asp:RangeValidator>
                                                                    </td>
                                                                    <td valign="top" align="left" width="8%">
                                                                        <asp:Label runat="server" Width="50%" CssClass="normalTextSmaller" ID="lblatime"
                                                                            Visible="false" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "arrivaltime"))%>'></asp:Label>
                                                                        <asp:TextBox runat="server" Width="50%" CssClass="normalTextSmaller" ID="txtatime"
                                                                            Text='<%# GetTime(DataBinder.Eval(Container.DataItem, "arrivaltime"))%>'></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtatime"
                                                                            CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Invalid time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                                                                            runat="server"></asp:RegularExpressionValidator>
                                                                    </td>
                                                                    <td valign="top" align="left" width="10%">
                                                                        <asp:Label runat="server" Width="50%" CssClass="normalTextSmaller" ID="lbldtime"
                                                                            Visible="false" Text='<%# GetDate(DataBinder.Eval(Container.DataItem, "departuretime"))%>'></asp:Label>
                                                                        <asp:TextBox runat="server" Width="50%" CssClass="normalTextSmaller" ID="txtdtime"
                                                                            Text='<%# GetTime(DataBinder.Eval(Container.DataItem, "departuretime"))%>'></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="Regularexpressionvalidator2" ControlToValidate="txtdtime"
                                                                            CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Invalid time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                                                                            runat="server"></asp:RegularExpressionValidator>
                                                                    </td>
                                                                    <td valign="top" align="left" width="20%">
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="lbservice" Visible="false"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "servicetypeid")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="lbservicegroupid" Visible="false"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "servicegroupid")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" ID="dailyrunstopid" Visible="false"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "dailyrunatmid")%>'></asp:Label>
                                                                        <asp:DropDownList runat="server" CssClass="normalTextSmaller" DataValueField="servicetypeid"
                                                                            DataTextField="servicetype" Width="100%" ID="ddlservice" ClientIdMode="Static"  onchange="changeindex()" onselectedindexchanged="ddlservice_SelectedIndexChanged" AutoPostBack="true"    >
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtliab"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "atmamount")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvliab" ControlToValidate="txtliab" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="Double"></asp:RangeValidator>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtswap" ClientIdMode="Static"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "swapamount")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvswap" ControlToValidate="txtswap" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="Double"></asp:RangeValidator>
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtqty"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "quantity")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvqty" ControlToValidate="txtqty" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid Quantity" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999" Type="integer"></asp:RangeValidator>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtrepl" ClientIdMode="Static"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "repleamount")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvrepl" ControlToValidate="txtrepl" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="double"></asp:RangeValidator>
                                                                        <asp:TextBox runat="server" Width="75%" CssClass="normalTextSmaller" ID="txtpval"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "parcelvalue")%>'></asp:TextBox>
                                                                        <asp:RangeValidator ID="rgvpval" ControlToValidate="txtpval" CssClass="normalTextSmaller"
                                                                            Display="Dynamic" ErrorMessage="Invalid amount" runat="server" MinimumValue="0"
                                                                            MaximumValue="99999999999" Type="Double"></asp:RangeValidator>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblcomodity"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "comodityid")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblisamt"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "isamtrequired")%>'></asp:Label>
                                                                    </td>
                                                                    <td valign="top" align="right" width="10%">
                                                                        <asp:DropDownList runat="server" Width="75%" CssClass="normalTextSmaller" DataValueField="comodityid"
                                                                            DataTextField="comodity" ID="ddlcomodity">
                                                                        </asp:DropDownList>
                                                                    </td>
                                                                    <td valign="top" align="center" width="8%">
                                                                        <asp:CheckBox runat="server" CssClass="normalTextSmaller" ID="chkiscounted" Checked='<%# DataBinder.Eval(Container.DataItem, "iscounted")%>'>
                                                                        </asp:CheckBox>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblflg"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "flg")%>'></asp:Label>
                                                                        <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lblcnt"
                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "iscounted")%>'></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </AlternatingItemTemplate>
                                                    </asp:Repeater>
                                               </asp:Panel>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblmessage" CssClass="normalTextSmallerBold" runat="server" ForeColor="red"></asp:Label>
                                <asp:Label ID="lblmessage1" CssClass="normalTextSmallerBold" Visible="false"  runat="server" ForeColor="red"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <input id="ibsubmit" runat="server" type="submit" name="Submit" value="Submit" /></td>
                        </tr>
                    </table>
            </tr>
            <tr>
                <td colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>&nbsp;are mandatory
                        fields</span>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>&nbsp;Only closed Route
                        Sheet Data shown here</span>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>&nbsp;Whereever the Service Type list box displayed as a disabled, it means CBR data entry is exists for that atm. </span>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:TextBox ID="txt" Width="3%" Height="15px" ReadOnly="true" runat="server" BackColor="#dec9de"></asp:TextBox>
                    <span class="normalTextSmaller">are Stops</span>&nbsp;&nbsp;
                    <asp:TextBox ID="TextBox1" Width="3%" Height="15px" ReadOnly="true" runat="server"></asp:TextBox>
                    <span class="normalTextSmaller">are Atms</span>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
