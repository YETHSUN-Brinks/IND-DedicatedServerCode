<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.trupdateadhocstops" CodeFile="trUpdateAdhocStops.aspx.vb" MaintainScrollPositionOnPostback="true"  %>

<link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />

<head id="Head1" runat="server" >
    <title>Add Adhoc Stop in Route</title>
    <style type="text/css">
        .style1
        {
            width: 5%;
            height: 23px;
        }
        .style2
        {
            width: 14%;
            height: 23px;
        }
        .style3
        {
            width: 8%;
            height: 25px;
        }
        .style4
        {
            width: 5%;
            height: 42px;
        }
        .style5
        {
            width: 3%;
            height: 15px;
        }
        .style6
        {
            width: 14%;
            height: 25px;
        }
        
         .styleaddres
        {
            width: 3%;
            height: 25px;
            border-top-color:Blue;
        }
    </style>
    <!-- #Include virtual="../../js/global.js" -->
    <script language="javascript">
        function DateBetween(ObjSecDt, ObjSecTm, ObjThrdDt, ObjThrdTm, ObjFirstDt, ObjFirstTm) {
            if (TestString(ObjFirstTm.value) == false) {
                alert("Please Enter a Proper  Time");
                ObjFirstTm.focus();
                return false;
            }
            if ((ObjFirstDt.value != "") && (ObjFirstTm.value != "")) {


                // alert(ObjFirstDt +"::"+ ObjFirstTm.value +"::"+ ObjSecDt +"::"+ObjSecTm +"::"+ ObjThrdDt +"::"+ObjThrdTm)
                var objDate = ObjFirstDt;
                var objtime = ObjFirstTm.value;
                var objsDate = objDate.split('/');
                var objsTime = objtime.split(':');
                var objmyDate = new Date(objsDate[2], (objsDate[1] - 1), objsDate[0])
                objmyDate.setHours(objsTime[0], objsTime[1]);
                var txtDate = ObjSecDt;
                var txttime = ObjSecTm;
                var sDate = txtDate.split('/');
                var sTime = txttime.split(':');
                var myDate = new Date(sDate[2], (sDate[1] - 1), sDate[0])
                myDate.setHours(sTime[0], sTime[1]);

                var txtDate1 = ObjThrdDt;
                var txttime1 = ObjThrdTm;
                var sDate1 = txtDate1.split('/');
                var sTime1 = txttime1.split(':');
                var myDate1 = new Date(sDate1[2], (sDate1[1] - 1), sDate1[0])
                myDate1.setHours(sTime1[0], sTime1[1]);


                if (objmyDate < myDate) {

                    alert(" Date And Time should not be smaller than " + ObjSecDt + " " + ObjSecTm);
                    return false;
                }

            }

        }
    </script>
</head>
<body id="Body1" topmargin="0" leftmargin="0" runat="server" >
    <form id="form1" runat="server">
         <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td width="100%" colspan="2" align="left" valign="middle" background="../../images/top1bg.gif"
                height="58">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" valign="top">
                            <asp:Image runat="server" ID="imglogo" ImageUrl="../../Images/logo.gif" />
                        </td>
                        <td width="100%">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%" align="center">
                                        <asp:Label ID="lblprjname" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="100%" valign="bottom">
                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                            <tr>
                                                <td width="70%">
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <a href="#" runat="server" id="athelp" title="Help">Help</a>
                                                </td>
                                                <td>
                                                    <a href="#" title="Contact" runat="server" id="atcontact">Contact</a>
                                                </td>
                                                <td>
                                                    <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a>
                                                </td>
                                                <td class="li">
                                                    <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                    </b>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2" height="1" bgcolor="#0066cc">
               <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr >
            <td width="100%" colspan="2" height="19px" bgcolor="#8caee1" valign="top">
                <table cellspacing="0" cellpadding="0" border="0"  width="100%">
                    <tr>
                        <td colspan="2" align="left"  valign="top">
                            <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;
                                <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="traddorder.aspx" title="Home">Add Job in DailyRun</a></font>
                        </td>
                        <td >
                         
                            <%--<BA:approveatm ID="Approveatm1"  Visible ="true" runat="server"/>--%>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
      <tr>
            <td colspan="2" height="1" bgcolor="#0066cc">
               <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td bgcolor="#ffffff" width="80%" valign="top">
                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td align="center">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

         
        
    </table>

    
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
                            <HeaderStyle HorizontalAlign="Left" Width="2%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="300" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lblsrno" runat="server" Text="#" OnClick="SortMe" CommandArgument="srno"
                                    CommandName="srno"></asp:LinkButton>
                                <asp:ImageButton ID="imgsrno" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="srno" CausesValidation="False" CommandName="srno"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblsrno" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.srno")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="13%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="300" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lblbilltocustomer" runat="server" Text="Billing Customer" OnClick="SortMe" CommandArgument="billtocustomer"
                                    CommandName="billtocustomer"></asp:LinkButton>
                                <asp:ImageButton ID="imgbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="billtocustomer" CausesValidation="False" CommandName="billtocustomer"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbilltocustomer" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                                <asp:HiddenField runat="server" ID="hdnstopid" value='<%#DataBinder.Eval(Container, "DataItem.stopid")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="300" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstopname" runat="server" Text="Stop Name" OnClick="SortMe" CommandArgument="stopname"
                                    CommandName="stopname"></asp:LinkButton>
                                <asp:ImageButton ID="stopname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="stopname" CausesValidation="False" CommandName="stopname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopname" runat="server" Text='<%#DataBinder.Eval(container,"DataItem.stopname")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="230px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Stop Type" OnClick="SortMe" CommandArgument="substoptype"
                                    CommandName="substoptype" ID="lnksubstoptype"></asp:LinkButton>
                                <asp:ImageButton ID="substoptype" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="substoptype" CausesValidation="False" CommandName="substoptype"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.substoptype")%>'
                                    CssClass="normaltextsmaller" ID="lblsubstoptype">
                                </asp:Label>

                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Service" CommandArgument="servicetype"
                                    CommandName="servicetype" ID="Linkbutton6"></asp:LinkButton>

                            </HeaderTemplate>
                            <ItemTemplate>


                                <asp:DropDownList runat="server" ID="ddladhocactivity">
                                    <asp:ListItem Text="--Select--" Value="-1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Pickup" Value="Pickup"></asp:ListItem>
                                    <asp:ListItem Text="Delivery" Value="Delivery"></asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                            <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Commodity" CommandArgument="commodity"
                                    CommandName="commodity" ID="lnkcommodity"></asp:LinkButton>

                            </HeaderTemplate>
                            <ItemTemplate>


                                <asp:DropDownList runat="server" ID="ddlcommodity">
                                    <asp:ListItem Text="--Select--" Value="-1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Cash" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Chq/DD/Doc" Value="19"></asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="200px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Cust. Name" ID="lnkcustname"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" Width="100px" ID="txtCustName"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Pickup Address" ID="lnkpickupaddress"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" Width="130px" ID="txtpickupaddress" TextMode="MultiLine" ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Dep./Del. Address" ID="lnkpickupaddress"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" Width="130px" ID="txtdepaddress" TextMode="MultiLine" ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="200px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="SR.Number" ID="lnksrnumber"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" ID="txtSrNumber"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="200px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Amount" ID="lnkamount"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" ID="txtamount"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="200px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="CRN. No." ID="lnkcrnno"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" ID="txtcrnno"  ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="200px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Acc. No" ID="lnkaccountno"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" CssClass="fr5" ID="txtaccountno"  ></asp:TextBox>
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
            <td class="normalTextSmaller" align="left" colspan="2">
                <asp:Label ID="lblmessage2" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="100%">
                <table width="100%" border="0">
                    <tr>
                        <td valign="top" align="right" width="20%"></td>
                        <td valign="top" align="left" width="55%">
                            <input onclick="cancelme('../dr/drlist.aspx')" type="button" value="Cancel" accesskey="C">
                            <asp:Button ID="btnsubmit" Text="Submit" runat="server" Visible='<%# Session("IsAddStopAllowed")%>'></asp:Button>
                            <asp:Button ID="btnsubmitatm" Text="Add More Atm" runat="server" Visible='<%# Session("IsAddAtmAllowed")%>' AccessKey="A"></asp:Button>
                            <asp:Button runat="server" ID="btnsumbitstops" Text="Add More Stops" Visible='<%# Session("IsAddStopAllowed")%>' AccessKey="S"></asp:Button>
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
</form>
</body>
