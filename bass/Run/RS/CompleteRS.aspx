<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.CompleteRS" CodeFile="CompleteRS.aspx.vb" %>

<script language="javascript">
    //	 function isValidDate(txthodate)
    function isValidDate() {   //alert("Hi");          
        //var obj = txthodate.value;                
        var obj = document.getElementById('<%=txtrundate.ClientID%>');
        //alert(obj.value);

        var dateExpression = /^([0-9]){2}(\/){1}([0-9]){2}(\/)([0-9]){4}$/;
        if (obj.value != '') {
            if (obj.value.search(dateExpression) == -1) {
                obj.focus();
                alert("Please enter proper date Ex. DD/MM/YYYY.");
                return false;
            }
            return true;
        }
        else {
            obj.focus();
            alert("Please enter date Ex. DD/MM/YYYY.");
            return false;
        }
        return true;
    }
</script>
<html>
<head>
    <title>RouteSheet Deatils</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link href="../../css/styles.css" type="text/css" rel="stylesheet">
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="Form1" method="post" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img` src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Run Date
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            Run No
                        </td>
                        <td class="smlheading" valign="top" width="4%">
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Width="88px" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            <asp:TextBox ID="txtrundate" runat="server" Width="80%" CssClass="fr2"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtrundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                            </asp:RegularExpressionValidator>
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" DataValueField="branchid"
                                CssClass="fr2" AutoPostBack="True">
                            </asp:DropDownList>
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
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton ID="ibsearch" runat="server" ImageUrl="../../Images/search1.gif"
                                AccessKey="s"></asp:ImageButton>&nbsp;&nbsp;
                            <asp:Button ID="homelink" Text="Home Page" runat="server" />
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
            <tr>
                <td valign="top" align="left">
                    <table cellspacing="2" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td valign="top" width="60%">
                                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                    <tr>
                                        <tr>
                                            <td valign="top">
                                                <asp:DataList ID="dlbc" Width="100%" BorderColor="#ffffff" Font-Names="verdana" CellSpacing="0"
                                                    CellPadding="2" BorderStyle="None" ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee"
                                                    HeaderStyle-ForeColor="#ffffff" runat="server" DataKeyField="dailyrunid">
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderTemplate>
                                                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                                            <tr>
                                                                <td width="5%" align="left">
                                                                </td>
                                                                <td width="25%" align="left">
                                                                    <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                                                        CommandName="BranchName" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="BranchName"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="10%" align="left">
                                                                    <%--<asp:LinkButton ID="LinkButton1" runat="server" Text='Run No' CommandArgument="ibrundate"
                                                                        CommandName="rundate" OnClick="SortMe"></asp:LinkButton>--%>
                                                                    <%--<asp:ImageButton ID="ibrundate" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="ibrundate" CausesValidation="False" CommandName="rundate"
                                                                        OnClick="SortMe"></asp:ImageButton>--%>
                                                                    <asp:LinkButton ID="LinkButton1" runat="server" Text='Run No' CommandArgument="runno"
                                                                        CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="runno" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="runno" CausesValidation="False" CommandName="runno"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <%-- <td width="10%" valign="top">
                                                                            <asp:LinkButton ID="lbrunno" runat="server" Text='RunNo' CommandArgument="ibrunno"
                                                                                CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                                                        <asp:ImageButton ID="ibrunno" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                                Visible="false" CommandArgument="ibrunno" CausesValidation="False" CommandName="runno"
                                                                                OnClick="SortMe"></asp:ImageButton>
                                </td>--%>
                                                                <td width="8%" align="left">
                                                                    <asp:LinkButton ID="lbsttime" runat="server" Text='S.T' CommandArgument="ibsttime"
                                                                        OnClick="SortMe" CommandName="starttime"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibsttime" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                                        Visible="false" CommandArgument="ibsttime" CausesValidation="False" CommandName="starttime"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="8%" align="left">
                                                                    <asp:LinkButton ID="lbendtime" runat="server" Text='E.T' CommandArgument="ibendtime"
                                                                        OnClick="SortMe" CommandName="endtime"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibendtime" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="ibendtime" CausesValidation="False" CommandName="endtime"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="22%" align="left">
                                                                    <asp:LinkButton ID="lbatmoff1" runat="server" Text='AtmOff1' CommandArgument="ibatmoff1"
                                                                        CommandName="fname" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibatmoff1" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="ibatmoff1" CausesValidation="False" CommandName="fname"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                                <td width="22%" align="left">
                                                                    <asp:LinkButton ID="lbatmoff2" runat="server" Text='AtmOff2' CommandArgument="ibatmoff2"
                                                                        CommandName="atmoff2lname" OnClick="SortMe"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibatmoff2" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                                        Visible="false" CommandArgument="ibatmoff2" CausesValidation="False" CommandName="atmoff2lname"
                                                                        OnClick="SortMe"></asp:ImageButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                                            <tr>
                                                                <td valign="top" width="5%" align="left">
                                                                    <asp:Label ID="lbldailyrunid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>'>
                                                                    </asp:Label>
                                                                    <asp:ImageButton ID="hledit" AlternateText="Edit Header" CommandName="ShowForm" AccessKey="E"
                                                                        runat="server" ImageUrl="../../images/icon-pencil.gif" Visible='<%# Session("IsEditAllowed")%>'>
                                                                    </asp:ImageButton>
                                                                </td>
                                                                <td width="25%" valign="top" align="left">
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
                                                                    <%--<asp:LinkButton Visible="True" ID="lbrun" CssClass="normalTextSmaller" runat="server"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.rundate")%>' CommandName='select'></asp:LinkButton>--%>
                                                                    <%--<asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.rundate")%>'></asp:Label>--%>
                                                                    <asp:LinkButton Visible="True" ID="lbrun" CssClass="normalTextSmaller" runat="server"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>' CommandName='select'></asp:LinkButton>
                                                                    <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.rundate")%>'></asp:Label>
                                                                </td>
                                                                <%-- <td valign="top" width="10%" align="left">
                                                                    <asp:TextBox ID="txtrouteamt" Visible="False" Width="100%" MaxLength="9" CssClass="fr2"
                                                                    runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>'></asp:TextBox>
                                                                    <asp:Label ID="lblrouteamt" runat="server" CssClass="normalTextSmallerbOLD" Visible="True"
                                                                    Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>'></asp:Label>
                                                                </td>--%>
                                                                <td valign="top" width="8%" align="left">
                                                                    <asp:Label ID="lblst" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                                        Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.starttime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="8%" align="left">
                                                                    <asp:Label ID="lblend" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                                        Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.endtime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="22%" align="left">
                                                                    <asp:Label runat="server" ID="lblatmoff1" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid")%>'></asp:Label>
                                                                    <asp:Label runat="server" ID="lblatmf1" Width="125" CssClass="normalTextSmaller"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.fname") %>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="22%" align="left">
                                                                    <asp:Label runat="server" ID="lblatmoff2" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid")%>'></asp:Label>
                                                                    <asp:Label runat="server" ID="lblatm2" Width="125" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2fname") %>'></asp:Label>
                                                                    <asp:Label runat="server" ID="lbldr" CssClass="normalTextSmaller" Visible="False"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.dailyrunid")%>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                    <SelectedItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                                            <tr>
                                                                <td valign="top" align="left" width="5%">
                                                                    <asp:Label ID="lbldailyrunid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunid")%>'>
                                                                    </asp:Label>
                                                                    <asp:ImageButton ID="hledit1" AlternateText="Edit Header" CommandName="ShowForm"
                                                                        runat="server" ImageUrl="../../images/icon-pencil.gif" Visible='<%# Session("IsEditAllowed")%>'>
                                                                    </asp:ImageButton>
                                                                </td>
                                                                <td width="18%" valign="top">
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.branchid")%>'
                                                                        ID="slblbranchid"></asp:Label>
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.rundate")%>'
                                                                        ID="slblrundate"></asp:Label>
                                                                    <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.shiftid")%>'
                                                                        ID="slblshiftid"></asp:Label>
                                                                    <asp:Label ID="slblbranchname" CssClass="normalTextSmaller" runat="server" Visible="true"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="14%" align="left">
                                                                    <asp:LinkButton Visible="True" ID="slbruno" CssClass="normalTextSmaller" runat="server"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>' CommandName='deselect'></asp:LinkButton>
                                                                    <asp:Label ID="slblruno" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.rundate")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="8%" align="left">
                                                                    <asp:Label ID="slblst" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                                        Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.starttime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="8%" align="left">
                                                                    <asp:Label ID="slblstoptime" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                                        Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.endtime"))%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="18%" align="left">
                                                                    <asp:Label runat="server" ID="slblatmoff1" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid")%>'></asp:Label>
                                                                    <asp:Label runat="server" ID="slblatm1" Width="125" CssClass="normalTextSmaller"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.fname") %>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="18%" align="left">
                                                                    <asp:Label runat="server" ID="slblatmoff2" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid")%>'></asp:Label>
                                                                    <asp:Label runat="server" ID="slblatm2" Width="125" CssClass="normalTextSmaller"
                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2fname") %>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="left">
                                                                </td>
                                                                <td valign="top" width="3%" align="left">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" width="100%" colspan="9">
                                                                    <table cellspacing="2" cellpadding="1" width="100%" bgcolor="#ffffff" border="0">
                                                                        <tr>
                                                                            <td width="10%">
                                                                                &nbsp;
                                                                            </td>
                                                                            <td valign="top" width="90%">
                                                                                <asp:DataList ID="dlbc1" runat="server" BorderColor="#ffffff" DataKeyField="dailyrunatmid"
                                                                                    DataMember="dailyrunid" CellSpacing="0" OnItemCommand="dlbc1_ItemCommand" OnItemDataBound="dlbc1_ItemDataBound"
                                                                                    CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                                                    HeaderStyle-ForeColor="#ffffff" EnableViewState="True" GridLines="Both">
                                                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                                                    <HeaderTemplate>
                                                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                                                            <tr class="normalTextSmallerBold">
                                                                                                <td valign="top" align="center" width="2%">
                                                                                                </td>
                                                                                                <td valign="top" width="17%">
                                                                                                    Customer
                                                                                                </td>
                                                                                                <td valign="top" width="10%">
                                                                                                    Atm/Stop id
                                                                                                </td>
                                                                                                <td valign="top" width="10%">
                                                                                                    Amt
                                                                                                </td>
                                                                                                <td valign="top" width="10%">
                                                                                                    Arrival Time
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <table cellspacing="2" id="child" runat="server" cellpadding="1" border="0" width="100%">
                                                                                            <tr>
                                                                                                <td align="center" width="2%">
                                                                                                    <asp:ImageButton ID="ibselect" Visible='<%# Session("IsEditAllowed")%>' AlternateText="Edit Detail"
                                                                                                        CommandName="Select" runat="server" ImageUrl="../../images/icon-pencil.gif">
                                                                                                    </asp:ImageButton>
                                                                                                </td>
                                                                                                <td valign="top" width="17%" align="Left">
                                                                                                    <asp:Label ID="lblcustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.atmsite")%>' />
                                                                                                </td>
                                                                                                <td valign="top" width="10%" align="Left">
                                                                                                    <%--<asp:LinkButton Visible="True" ID="lbrun" CssClass="normalTextSmaller" runat="server"
                                                                                                        Text='<%#DataBinder.Eval(Container,"DataItem.atmnumber")%>'></asp:LinkButton>--%>
                                                                                                    <asp:Label ID="lblatm" CssClass="normalTextSmaller" Visible="true" runat="server"
                                                                                                        Text='<%# DataBinder.Eval(Container,"Dataitem.atmnumber")%>' />
                                                                                                </td>
                                                                                                <td valign="top" width="10%" align="Left">
                                                                                                    <asp:Label ID="txtatmamt" Width="75%" CssClass="normalTextSmaller" runat="server"
                                                                                                        Text='<%# DataBinder.Eval(Container,"Dataitem.atmamount")%>'></asp:Label>
                                                                                                </td>
                                                                                                <td valign="top" width="10%" align="Left">
                                                                                                    <asp:Label ID="lbldratmid" CssClass="normalTextSmaller" Visible="false" runat="server"
                                                                                                        Text='<%# DataBinder.Eval(Container,"Dataitem.dailyrunatmid")%>' />
                                                                                                    <asp:Label ID="lbldid" CssClass="normalTextSmaller" Visible="false" runat="server"
                                                                                                        Text='<%# DataBinder.Eval(Container,"Dataitem.dailyrunid")%>' />
                                                                                                    <asp:Label ID="lbatime" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.arrivaltime")%>' />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </ItemTemplate>
                                                                                </asp:DataList>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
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
                            </td>
                            <td width="40%" valign="top">
                                <asp:FormView DataKeyNames="dailyrunid" ID="frmroute" OnDataBound="frmroute_DataBound"
                                    OnItemCommand="frmroute_ItemCommand" runat="server">
                                    <ItemTemplate>
                                        <table align="right">
                                            <tr>
                                                <td class="tableHeaderText" bgcolor="#117fc0" colspan="2">
                                                    <asp:Label ID="lbltitle" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left">
                                                    <span class="normalTextSmallerBold">ATM Id/Stop Id <font color="red"><b></b></font>
                                                    </span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lbldratmid" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "dailyrunatmid")%>'
                                                        runat="server" />
                                                    <asp:Label runat="server" ID="lblstopt" Visible="false" CssClass="normalTextSmaller"
                                                        Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>'></asp:Label>
                                                    <asp:Label Visible="false" ID="lblupperlockid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "upperlockid")%>'
                                                        runat="server" />
                                                    <asp:Label ID="lblstid" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>'
                                                        runat="server" />
                                                    <asp:Label Visible="False" ID="lbllowerlockid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "lowerlockid")%>'
                                                        runat="server" />
                                                    <asp:Label runat="server" CssClass="normalTextSmaller" ID="lblatmid" Text='<%# Bind("atmnumber") %>'></asp:Label>
                                                    <asp:Label runat="server" CssClass="normalTextSmaller" Visible="false" ID="lbldailyat"
                                                        Text='<%# Bind("dailyrunatmid") %>'></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left">
                                                    <span class="normalTextSmallerBold">Status </span>
                                                </td>
                                                <td bgcolor="#eeeeee">
                                                    <asp:Label ID="lblstname" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="30%">
                                                    <span class="normalTextSmallerBold">Atm Off 1</span>
                                                </td>
                                                <td valign="top" align="left" width="70%">
                                                    <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold" Text='<%# Bind("atmofficer1name") %>'>></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerBold">Service Type <font color="red"><b></b></font>
                                                    </span>
                                                </td>
                                                <td>
                                                    <asp:Label runat="server" ID="lblservice" Visible="false" Text='<%# Bind("servicetypeid") %>'></asp:Label>
                                                    <asp:Label runat="server" ID="servicegroupid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "servicegroupid")%>'></asp:Label>
                                                    <asp:Label runat="server" ID="statusid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "statusid")%>'></asp:Label>
                                                    <asp:DropDownList ID="ddlservice" runat="server" CssClass="fr2" DataTextField="servicetype"
                                                        DataValueField="servicetypeid">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerBold">KM <font color="red"><b></b></font></span>
                                                </td>
                                                <td bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtkm" Text='<%#DataBinder.Eval(Container,"DataItem.km")%>' runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerBold">ATM Date <font color="red"><b></b></font></span>
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtstartdate" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.arrivaltime"))%>'
                                                        runat="server" MaxLength="10" CssClass="fr2"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerBold">Arrival Time </span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtat" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.arrivaltime"))%>'
                                                        runat="server" CssClass="fr2"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerBold">Depat Date <font color="red"><b></b></font></span>
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtstopdate" runat="server" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.departuretime"))%>'
                                                        CssClass="fr2"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerBold">Depat Time </span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtdepttime" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.departuretime"))%>'
                                                        runat="server" CssClass="fr2"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="30%" style="height: 21px">
                                                    <asp:Label ID="lbllbldramt" CssClass="normalTextSmallerBold" Text="Liability Amt"
                                                        runat="server"></asp:Label>
                                                </td>
                                                <td valign="top" align="left" width="70%" style="height: 21px">
                                                    <%--<asp:Label id="lbldramt" CssClass="normalTextSmallerBold" Runat="server"
	                                    		Text='<%#DataBinder.Eval(Container,"DataItem.atmamount")%>'> </asp:Label>--%>
                                                    <asp:TextBox ID="lbldramt" MaxLength="10" CssClass="fr2" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.atmamount")%>'></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="30%">
                                                    <asp:Label ID="LblSwapAmt" CssClass="normalTextSmallerBold" Text="Swap Amt" runat="server"></asp:Label>
                                                </td>
                                                <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="TxtSwapAmt" MaxLength="10" runat="server" CssClass="fr2" Text='<%#DataBinder.Eval(Container,"DataItem.swapamount")%>'>
                                                    </asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="30%">
                                                    <%--<asp:Label id="LblReplAmt" CssClass="normalTextSmallerBold"  
		                                                Text = "Replenish Amt"Runat="server"></asp:Label>--%>
                                                    <asp:Label ID="LblReplAmt" CssClass="normalTextSmallerBold" Text="Replenish Amt"
                                                        runat="server"></asp:Label>
                                                </td>
                                                <td valign="top" align="left" width="70%">
                                                    <asp:TextBox ID="TxtReplAmt" MaxLength="10" runat="server" CssClass="fr2" Text='<%#DataBinder.Eval(Container,"DataItem.repleamount")%>'>
		                                                ></asp:TextBox>
                                                </td>
                                                <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="40%">
                                                    <asp:Label ID="lbcom" runat="server" Text="Comodity" CssClass="normalTextSmallerBold"> </asp:Label>
                                                </td>
                                                <td valign="top" align="left" width="60%">
                                                    <asp:DropDownList ID="ddlcomodity" runat="server" DataValueField="comodityid" DataTextField="comodity"
                                                        CssClass="fr2">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <asp:Label ID="spnqty" Text="Qty" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtqty" MaxLength="10" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.quantity")%>'>
                                                        ></asp:TextBox>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <%--<asp:Label ID="spnparcel" runat="server" Text = "Parcel Value" CssClass="normalTextSmallerBold"> Parcel Value</</asp:Label>--%>
                                                    <asp:Label ID="spnparcel" CssClass="normalTextSmallerBold" Text="Parcel Value" runat="server"></asp:Label>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtvalue" runat="server" MaxLength="10" Text='<%#DataBinder.Eval(Container,"DataItem.parcelvalue")%>'>
                                                        ></asp:TextBox>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="40%">
                                                    <asp:Label ID="spncl" CssClass="normalTextSmallerBold" Text="Close Seal" runat="server"></asp:Label>
                                                    <%--<asp:Label ID="LblClose" Visible="true" CssClass="normalTextSmallerBold" text="Close Seal"
				                                            Runat="server"></asp:Label>--%>
                                                </td>
                                                <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtcloseseal" MaxLength="10" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.closeseal")%>'>
                                                         CssClass="fr5"></asp:TextBox>
                                                    <asp:Label ID="lblcloseseal" Text="N/A Lock Not Open" CssClass="normalTextSmallerBold"
                                                        ForeColor="red" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="40%">
                                                    <%--<asp:Label ID="spnau" runat="server"  Text = "Audit Count"CssClass="normalTextSmallerBold"> 
				                                         </asp:Label>--%>
                                                    <asp:Label ID="spnau" Text="Audit Count" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                </td>
                                                <td valign="top" align="left" width="60%">
                                                    <%--<asp:TextBox ID="txtac" runat="server" CssClass="fr5" MaxLength ="10"
                                                        Text='<%#DataBinder.Eval(Container,"DataItem.auditcount")%>'>
                                                        ></asp:TextBox>--%>
                                                    <asp:TextBox ID="txtac" MaxLength="10" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.auditcount")%>'>
                                                         CssClass="fr5"></asp:TextBox>
                                                    <asp:Label ID="lblac" Text="N/A Lock Not Open" CssClass="normalTextSmallerBold" ForeColor="red"
                                                        runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerBold">Counted</span>
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:CheckBox ID="cbcounted" runat="server" Checked="true" CssClass="fr2"></asp:CheckBox>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="30%">
                                                    <asp:Label ID="lbloprresult" Visible="true" CssClass="normalTextSmallerBold" Text="Operation Result"
                                                        runat="server"></asp:Label>
                                                </td>
                                                <td valign="top" align="left" width="70%">
                                                    <asp:Label runat="server" ID="LblOperation" Visible="false" Text='<%# Bind("oprresult") %>'></asp:Label>
                                                    <asp:DropDownList ID="ddloprresult" CssClass="fr2" Visible="true" runat="server">
                                                        <asp:ListItem Value="0">Successful-0</asp:ListItem>
                                                        <asp:ListItem Value="1">Operation Failed-F</asp:ListItem>
                                                        <asp:ListItem Value="2">Oper Code Not Attempted-Z</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <%--<asp:DropDownList ID="DropDownList1" runat="server" CssClass="fr2" DataTextField="servicetype"
                                                            DataValueField="servicetypeid">
                                                        </asp:DropDownList>--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <asp:Label ID="LblStatus" Text="" CssClass="normalTextSmallerBold" ForeColor="red"
                                                    runat="server"></asp:Label>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <asp:Button ID="btnsubmit" runat="server" Text="Submit" CommandName="Submit" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="CancelButton" Text="Cancel" CommandName="Close" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="normalTextSmaller" align="center" colspan="2">
                                                    <asp:Label ID="lblmesg" EnableViewState="false" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:FormView>
                                <asp:FormView ID="frmheader" runat="server" OnDataBound="frmheader_DataBound" OnItemCommand="frmheader_ItemCommand"
                                    DataKeyNames="dailyrunid">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                                    <asp:Label ID="lbltitle" runat="server">Edit Route Sheet Header Information</asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 21px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Branch <font color="red"><b></b></font></span>
                                                </td>
                                                <td style="height: 21px" valign="top">
                                                    <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold" Text='<%#Bind("branchname")%>'></asp:Label>
                                                    <asp:Label ID="lblbranchid" runat="server" Visible="False" Text='<%#Bind("branchid")%>'></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 19px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Run No<font color="red"> <b></b></font></span>
                                                </td>
                                                <td style="height: 19px" valign="top" bgcolor="#eeeeee">
                                                    <asp:Label ID="lblrunno" runat="server" CssClass="normalTextSmallerBold" Text='<%#Bind("runno") %>'></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 19px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Atm Officer 1<font color="red"> <b></b></font>
                                                    </span>
                                                </td>
                                                <td style="height: 19px" valign="top">
                                                    <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold" Text='<%#Bind("fname") %>'></asp:Label>
                                                </td>
                                                <asp:Label runat="server" ID="lblatmoff1Id" Text='<%#Bind("atmofficer1empid")%>'
                                                    Visible="false"></asp:Label>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px;"  align="left" width="189">
                                                    <span class="normalTextSmallerBold">Atm Officer 2<font color="red"> <b></b></font>
                                                    </span>
                                                </td>
                                                <td bgcolor="#eeeeee">
                                                    
                                                    <asp:Label runat="server" ID="lblatmoff2Id" Text='<%#Bind("atmofficer2empid")%>'
                                                        Visible="false"></asp:Label>
                                                    
                                                    <asp:Label runat="server" ID="lblatmoff2branch" Text='<%#Bind("atmofficer2_branch")%>'
                                                        Visible="false"></asp:Label>
                                                    <asp:DropDownList ID="ddlatmo2branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlatmo2branch_OnSelectedIndexChanged"
                                                        DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="DDatmoff2" runat="server"  Width ="220px" DataTextField="fname"
                                                        DataValueField="employeeid" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                  
                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Vehicle <font color="red"><b></b></font></span>
                                                </td>
                                                <td valign="top">
                                                    <asp:Label runat="server" ID="lblveid" Text='<%#Bind("vehicleid")%>' Visible="false"></asp:Label>
                                                    <asp:Label runat="server" ID="lblvehiclabranch" Text='<%#Bind("vehicle_branch")%>' Visible="false"></asp:Label>
                                                    <asp:DropDownList ID="ddlvehiclebranch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlvehiclebranch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                
                                                    <asp:DropDownList ID="ddlvehicle" runat="server" Width ="220px" CssClass="fr2" DataTextField="vehicleno"
                                                        DataValueField="branchvehicleid">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                    <asp:RangeValidator ID="reqvehicle" Enabled="false" runat="server" CssClass="normalTextSmaller"
                                                        Type="Integer" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select vehicle"
                                                        Display="Dynamic" ControlToValidate="ddlvehicle"></asp:RangeValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 15px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Driver <font color="red"><b></b></font></span>
                                                </td>
                                                <td style="height: 15px" valign="top" bgcolor="#eeeeee">
                                                <asp:Label runat="server" ID="lbldriverbranch" Text='<%#Bind("driver_branch")%>' Visible="false"></asp:Label>
                                                    <asp:Label runat="server" ID="lbldriverid" Text='<%#Bind("driver")%>' Visible="false"></asp:Label>
                                                    <asp:DropDownList ID="ddldriverbranch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddldriverbranch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddldriver" runat="server" Width ="220px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                    <asp:RangeValidator ID="rgvdriver" Enabled="false" runat="server" CssClass="normalTextSmaller"
                                                        Type="Integer" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Driver"
                                                        Display="Dynamic" ControlToValidate="ddldriver"></asp:RangeValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Gunman 1 <font color="red"><b></b></font></span>
                                                </td>
                                                <td style="height: 20px" valign="top">
                                                <asp:Label runat="server" ID="lblgunman1branch" Text='<%#Bind("gunman1_branch")%>' Visible="false"></asp:Label>
                                                    <asp:Label runat="server" ID="lblgun1id" Text='<%#Bind("gunman1")%>' Visible="false"></asp:Label>
                                                    <asp:DropDownList ID="ddlgunman1branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlgunman1branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlgunman1" runat="server" Width ="220px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                    <asp:RangeValidator ID="reggunman" Enabled="false" runat="server" CssClass="normalTextSmaller"
                                                        Type="Integer" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Gunman1"
                                                        Display="Dynamic" ControlToValidate="ddlgunman1"></asp:RangeValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Gunman 2 <font color="red"><b></b></font></span>
                                                </td>
                                                <td style="height: 20px" valign="top" bgcolor="#eeeeee">
                                                <asp:Label runat="server" ID="lblgun2branch" Text='<%#Bind("gunman2_branch")%>' Visible="false"></asp:Label>
                                                    <asp:Label runat="server" ID="lblgun2id" Text='<%#Bind("gunman2")%>' Visible="false"></asp:Label>
                                                    <asp:DropDownList ID="ddlgunman2branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlgunman2branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlgunman2" runat="server" Width ="220px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Loader 1 </span>
                                                </td>
                                                <td style="height: 20px" valign="top">
                                                <asp:Label runat="server" ID="lblloader1branch" Text='<%#Bind("loader1_branch")%>' Visible="false"></asp:Label>
                                                    <asp:Label runat="server" ID="lblloader1id" Text='<%#Bind("loader1id")%>' Visible="false"></asp:Label>
                                                    <asp:DropDownList ID="ddlloader1branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlloader1branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlloader1" runat="server" Width ="220px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Loader 2 <font color="red"><b></b></font></span>
                                                </td>
                                                <td style="height: 20px" valign="top" bgcolor="#eeeeee">
                                                <asp:Label runat="server" ID="lblloader2branch" Text='<%#Bind("loader2_branch")%>' Visible="false"></asp:Label>
                                                    <asp:Label runat="server" ID="lblloaderid" Text='<%#Bind("loader2id")%>' Visible="false"></asp:Label>
                                                    <asp:DropDownList ID="ddlloader2branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlloader2branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlloader2" runat="server" Width ="220px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Start Date <font color="red"><b></b></font></span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtstartdate" Enabled="false" runat="server" CssClass="fr2" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.starttime"))%>'
                                                        MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator2"
                                                            Enabled="false" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                                            ErrorMessage="Please enter Start Date" ControlToValidate="txtstartdate"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txtstartdate"
                                                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Start Time <font color="red"><b></b></font></span>
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtstarttime" runat="server" CssClass="fr2" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.starttime"))%>'
                                                        MaxLength="50"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="starttimerefv" Enabled="false" runat="server" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter Start Time" ControlToValidate="txtstarttime"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtstarttime" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                                                        runat="server"></asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Stop Date <font color="red"><b></b></font></span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.endtime"))%>'
                                                        MaxLength="50"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter proper Date Ex. 01/02/2005" ControlToValidate="txtstopdate"
                                                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Stop Time </span>
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtstoptime" runat="server" CssClass="fr2" Text='<%#GetTime(DataBinder.Eval(Container,"DataItem.endtime"))%>'
                                                        MaxLength="50"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtstoptime"
                                                        CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Enter Proper Time"
                                                        ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])" runat="server"></asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Km Out <font color="red"><b></b></font></span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtkmout" runat="server" CssClass="fr2" Text='<%#Bind("kmout")%>'
                                                        MaxLength="50"></asp:TextBox>
                                                    <asp:RangeValidator ID="Rangevalidator2" Enabled="false" runat="server" CssClass="normalTextSmaller"
                                                        Type="Integer" MinimumValue="0" MaximumValue="999999" ErrorMessage="Please Enter Proper Km"
                                                        Display="Dynamic" ControlToValidate="txtkmout"></asp:RangeValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="189">
                                                    <span class="normalTextSmallerBold">Km In
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtkmin" runat="server" CssClass="fr2" Text='<%#Bind("kmin")%>'
                                                        MaxLength="50"></asp:TextBox>
                                                    <%--<asp:CompareValidator ID="comkminout" runat="server"
                                                                CssClass="normalTextSmaller" Type="Integer" ErrorMessage="Km in should be Grether than Km Out"
                                                                Display="Dynamic" ControlToValidate="txtkmin" Operator="GreaterThanEqual" ControlToCompare="txtkmout"></asp:CompareValidator>--%>
                                                    <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                                                        Type="Integer" MinimumValue="0" MaximumValue="999999" ErrorMessage="Please Enter Proper Km"
                                                        Display="Dynamic" ControlToValidate="txtkmin"></asp:RangeValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 189px" valign="top" align="left" width="25%">
                                                    <span class="normalTextSmallerbold">
                                                        <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top" align="left" width="25%">
                                                    <span class="normalTextSallermbold">
                                                        <asp:Label ID="lblmodifiedon" CssClass="normalTextSmallerbold" Text="Modified On"
                                                            runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                </td>
                                                <td valign="top" bgcolor="#eeeeee">
                                                    <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                                                </td>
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
                                                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                                                            Visible="False"></asp:Label></font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <font color="red">
                                                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                                                            Visible="False"></asp:Label></font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td width="100%" colspan="2">
                                                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                                                        <tr>
                                                            <td width="25%">
                                                            </td>
                                                            <td valign="top" align="left" width="15%">
                                                                <asp:Button ID="lbsubmit" runat="server" Text="Submit" CommandName="Submit" />
                                                            </td>
                                                            <td valign="top" align="left" width="20%">
                                                                <asp:Button ID="CancelButton" CausesValidation="false" Text="Cancel" CommandName="Close"
                                                                    runat="server" />
                                                            </td>
                                                            <td width="22%">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="normalTextSmaller" align="center" colspan="2">
                                                                <asp:Label ID="lblms" EnableViewState="false" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="normalTextSmaller" align="center" colspan="2">
                                                    <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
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
                                    </ItemTemplate>
                                </asp:FormView>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
    </table>
    <asp:HiddenField ID ="hdnAtmoff2branch" runat ="server" Value ="0" />
    <asp:HiddenField ID ="hdnvehiclebranch" runat ="server" Value ="0" />
    <asp:HiddenField ID ="hdndriverbranch" runat ="server" Value ="0" />
    <asp:HiddenField ID ="hdngunman1branch" runat ="server" Value ="0" />
    <asp:HiddenField ID ="hdngunman2branch" runat ="server" Value ="0" />
    <asp:HiddenField ID ="hdnloader1branch" runat ="server" Value ="0" />
    <asp:HiddenField ID ="hdnloader2branch" runat ="server" Value ="0" />
    </form>
</body>
</html>
