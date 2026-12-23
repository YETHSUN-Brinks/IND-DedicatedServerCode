<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DepositslipDetailView.aspx.cs"
    Inherits="DepositslipDetailView" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
    <script src="Jquery/jquery-1.11.1.js" type="text/javascript"></script>
   

    <script type="text/javascript">
        $(document).ready(function () {
            $("#Image1.imgthumbnail").mousedown(function () {
                $(this).animate({ height: '500', width: '500' }, 500);
            });
            $("#Image1.imgthumbnail").mouseleave(function () {
                $(this).animate({ height: '150', width: '150' }, 500);
            });
        });    
    </script>
    <style type="text/css">
        .imgthumbnail
        {
            height: 150px;
            width: 150px;
        }
        .imgdiv
        {
            height: 349px;
            width: 334px;
            background-color: #FFF;
            margin: 0px auto;
            padding: 10px;
            border: solid 1px #D3CFCB;
        }
        .divmaster
        {
            width: 100%;
            overflow: hidden;
            margin-bottom: 8px;
        }
        .divimgthumbnail
        {
            margin: 10px auto auto;
            float: left;
            margin-left: 10px;
        }
    </style>
    <%--popup image...--%>
    <style type="text/css">
        body
        {
            margin: 0;
            padding: 0;
            height: 100%;
        }
        
        .modal
        {
            display: none;
            position: absolute;
            top: 0px;
            left: 0px;
            background-color: black;
            z-index: 100;
            opacity: 0.8;
            filter: alpha(opacity=60);
            -moz-opacity: 0.8;
            min-height: 100%;
        }
        
        #divImage
        {
            display: none;
            z-index: 1000;
            position: fixed;
            top: 0;
            left: 0;
            background-color: White;
            height: 550px;
            width: 600px;
            padding: 3px;
            border: solid 1px black;
        }
    </style>
    <script type="text/javascript">

        function LoadDiv(url) {

            var img = new Image();

            var bcgDiv = document.getElementById("divBackground");

            var imgDiv = document.getElementById("divImage");

            var imgFull = document.getElementById("imgFull");

            var imgLoader = document.getElementById("imgLoader");

            imgLoader.style.display = "block";

            img.onload = function () {

                imgFull.src = img.src;

                imgFull.style.display = "block";

                imgLoader.style.display = "none";

            };

            img.src = url;

            var width = document.body.clientWidth;

            if (document.body.clientHeight > document.body.scrollHeight) {

                bcgDiv.style.height = document.body.clientHeight + "px";

            }

            else {

                bcgDiv.style.height = document.body.scrollHeight + "px";

            }

            imgDiv.style.left = (width - 650) / 2 + "px";

            imgDiv.style.top = "20px";

            bcgDiv.style.width = "100%";



            bcgDiv.style.display = "block";

            imgDiv.style.display = "block";

            return false;

        }

        function HideDiv() {
            var bcgDiv = document.getElementById("divBackground");
            var imgDiv = document.getElementById("divImage");
            var imgFull = document.getElementById("imgFull");
            if (bcgDiv != null) {

                bcgDiv.style.display = "none";
                imgDiv.style.display = "none";
                imgFull.style.display = "none";

            }
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table cellspacing="0" cellpadding="0" border="0" width="100%">
            <tr id="rdbpendingamdcompleted" runat="server">
                <td width="70%" style="border-bottom: 1pt solid black;">
                    <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                        AutoPostBack="True" Height="19px" Width="600px" Font-Bold="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                        <asp:ListItem Selected="True" Value="1">View Photo</asp:ListItem>
                        <asp:ListItem Value="2">Modified Details</asp:ListItem>
                        <asp:ListItem Value="3">View Denomination</asp:ListItem>
                        <asp:ListItem Value="4">Snorkel Details</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr id="Depositphototr" runat="server">
                <td style="height: 250px; width: 100%;" valign="top">
                    <%--Header Detail...--%>
                    <div style="width: 99.333%; border: 1px solid black;">
                        <asp:DataList ID="dlBurialPhoto" runat="server" Width="100%" RepeatColumns="1" RepeatDirection="Vertical"
                            HeaderStyle-BackColor="#eeeeee" HeaderStyle-CssClass="headerstyle" EnableViewState="True"
                            BorderStyle="None" ItemStyle-VerticalAlign="Top" Font-Names="verdana" BorderWidth="0 px"
                            BorderColor="#ffffff">
                            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                            <AlternatingItemStyle CssClass="grid-alternate-item" />
                            <ItemStyle CssClass="grid-alternate-item" />
                            <HeaderTemplate>
                                Deposit Details</HeaderTemplate>
                            <ItemStyle BackColor="White" ForeColor="Black" BorderWidth="2px" />
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td valign="top">
                                            <table cellpadding="5" cellspacing="5">
                                                <tr>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Service Customer:</b>
                                                        <asp:Label ID="Label26" runat="server"  Style="vertical-align: top; font-size: smaller;" Text='<%# Bind("servicecustomer") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Stop Description:</b>
                                                        <asp:Label ID="Label27" Style="vertical-align: top; font-size: smaller;" runat="server"
                                                            Text='<%# Bind("stopdesc") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Pickup Date
                                                            :</b>
                                                        <asp:Label ID="Label28" runat="server"  Style="vertical-align: top; font-size: smaller;" Text='<%# Bind("pickupdate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Pickup Amount:</b>
                                                        <asp:Label ID="Label29" Style="vertical-align: top; font-size: smaller;" runat="server"
                                                            Text=' <%# Bind("pickupamount","{0:n}") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">City Name:</b>
                                                        <asp:Label ID="Label30" Style="vertical-align: top; font-size: smaller;" runat="server"
                                                            Text='<%# Bind("cityname") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Deposit Slip
                                                            No:</b>
                                                        <asp:Label ID="Label31" runat="server" Style="vertical-align: top; font-size: smaller;"
                                                            Text='<%# Bind("depslipno") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Account No:</b>
                                                        <asp:Label ID="Label32" runat="server" Style="vertical-align: top; font-size: smaller;"
                                                            Text='<%# Bind("accountno") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Client Code:</b>
                                                        <asp:Label ID="Label33" runat="server" Style="vertical-align: top; font-size: smaller;"
                                                            Text='<%# Bind("clientcode") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Hierarchy Code:</b>
                                                        <asp:Label ID="Label34" runat="server" Style="vertical-align: top; font-size: smaller;"
                                                            Text='<%# Bind("hierarchycode") %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                    <%--Scratch Card Photo...--%>
                    <div style="width: 99.333%; border: 1px solid black; margin-top: 15px;">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td style="width: 100%;" valign="top">
                                    <asp:DataList ID="dlScratchCard" runat="server" Width="100%" RepeatColumns="6" RepeatDirection="Horizontal"
                                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" BorderStyle="None" ItemStyle-VerticalAlign="Top"
                                        Font-Names="verdana" BorderWidth="0 px" BorderColor="#ffffff">
                                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                        <AlternatingItemStyle CssClass="grid-alternate-item" />
                                        <ItemStyle CssClass="grid-alternate-item" />
                                        <HeaderTemplate>
                                            Scratch Card Photo</HeaderTemplate>
                                        <ItemStyle BackColor="White" ForeColor="Black" BorderWidth="2px" />
                                        <ItemTemplate>
                                            <div class="divimgthumbnail">
                                                <div class="divmaster">
                                                    <b style="vertical-align: middle; font-size: smaller;">Scratch Card No:</b>
                                                    <asp:Label ID="Label26" runat="server" Font-Size="Smaller" Text='<%# Bind("scratchcardno") %>'></asp:Label>
                                                </div>
                                                <%--<image id="Image1" class="imgthumbnail" style="font-size: 12px" alt="Photo awaited. Available shortly"
                                                    src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'> </image>--%>
                                                <asp:ImageButton ID="ImageButton1" runat="server" class="imgthumbnail" Style="font-size: 12px;"
                                                    alt="Photo awaited. Available shortly" src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'
                                                    OnClientClick="return LoadDiv(this.src);"></asp:ImageButton>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ForeColor="black" ID="lblnorecordfounddepslip" Visible='<%#bool.Parse((dlScratchCard.Items.Count==0).ToString())%>'
                                                Text="No records found" runat="server" />
                                        </FooterTemplate>
                                    </asp:DataList>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <%--Seal Photo...--%>
                    <div style="width: 99.333%; border: 1px solid black; margin-top: 15px;">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td style="width: 100%;" valign="top">
                                    <asp:DataList ID="dlSealPhoto" runat="server" Width="100%" RepeatColumns="6" RepeatDirection="Horizontal"
                                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" BorderStyle="None" ItemStyle-VerticalAlign="Top"
                                        Font-Names="verdana" BorderWidth="0 px" BorderColor="#ffffff">
                                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                        <AlternatingItemStyle CssClass="grid-alternate-item" />
                                        <ItemStyle CssClass="grid-alternate-item" />
                                        <HeaderTemplate>
                                            Seal Photo</HeaderTemplate>
                                        <ItemStyle BackColor="White" ForeColor="Black" BorderWidth="2px" />
                                        <ItemTemplate>
                                            <div class="divimgthumbnail">
                                                <div class="divmaster">
                                                    <b style="vertical-align: middle; font-size: smaller;">Seal No:</b>
                                                    <asp:Label ID="Label26" runat="server" Font-Size="Smaller" Text='<%# Bind("sealno") %>'></asp:Label>
                                                </div>
                                                <%--<image id="Image1" class="imgthumbnail" style="font-size: 12px" alt="Photo awaited. Available shortly"
                                                    src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'> </image>--%>
                                                <asp:ImageButton ID="ImageButton1" runat="server" class="imgthumbnail" Style="font-size: 12px;"
                                                    alt="Photo awaited. Available shortly" src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'
                                                    OnClientClick="return LoadDiv(this.src);"></asp:ImageButton>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ForeColor="black" ID="lblnorecordfounddepslip" Visible='<%#bool.Parse((dlSealPhoto.Items.Count==0).ToString())%>'
                                                Text="No records found" runat="server" />
                                        </FooterTemplate>
                                    </asp:DataList>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <%--Dep Slip Photo...--%>
                    <div style="width: 99.333%; border: 1px solid black; margin-top: 15px;">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td style="width: 100%;" valign="top">
                                    <asp:DataList ID="dlDepSlipPhoto" runat="server" Width="100%" RepeatColumns="6" RepeatDirection="Horizontal"
                                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" BorderStyle="None" ItemStyle-VerticalAlign="Top"
                                        Font-Names="verdana" BorderWidth="0 px" BorderColor="#ffffff">
                                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                        <AlternatingItemStyle CssClass="grid-alternate-item" />
                                        <ItemStyle CssClass="grid-alternate-item" />
                                        <HeaderTemplate>
                                            Deposit Slip Photo</HeaderTemplate>
                                        <ItemStyle BackColor="White" ForeColor="Black" BorderWidth="2px" />
                                        <ItemTemplate>
                                            <div class="divimgthumbnail">
                                                <div class="divmaster">
                                                    <b style="vertical-align: middle; font-size: smaller;">Dep Slip No:</b>
                                                    <asp:Label ID="Label26" runat="server" Font-Size="Smaller" Text='<%# Bind("depslipno") %>'></asp:Label>
                                                </div>
                                                <%-- <image id="Image1" class="imgthumbnail" style="font-size: 12px" alt="Photo awaited. Available shortly"
                                                    src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'
                                                    onclientclick="return LoadDiv(this.src);"> </image>--%>
                                                <asp:ImageButton ID="ImageButton1" runat="server" class="imgthumbnail" Style="font-size: 12px;"
                                                    alt="Photo awaited. Available shortly" src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'
                                                    OnClientClick="return LoadDiv(this.src);"></asp:ImageButton>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ForeColor="black" ID="lblnorecordfounddepslip" Visible='<%#bool.Parse((dlDepSlipPhoto.Items.Count==0).ToString())%>'
                                                Text="No records found" runat="server" />
                                        </FooterTemplate>
                                    </asp:DataList>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr id="modifiedDetailtr" runat="server">
                <td style="height: 250px; width: 100%;" valign="top" align="center">
                    <asp:Label ID="lblTitleParentGriddayendprocess" class="smlheading" Style="margin-left: 10px;
                        font-weight: bold" runat="server" Text="Modified Details"></asp:Label>
                    <div style="margin-bottom: 12pt; vertical-align: top;">
                        <asp:GridView ID="gvmodifieddata" runat="server" AutoGenerateColumns="false" CssClass="Grid"
                            Width="100%" DataKeyNames="billtocustomer" HeaderStyle-BackColor="#eeeeee" ShowHeaderWhenEmpty="true"
                            EmptyDataText="No Record Found." GridLines="Both">
                            <AlternatingRowStyle CssClass="grid-alternate-item" />
                            <Columns>
                                <%--   <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="left"
                                    SortExpression="billtocustomer" DataField="billtocustomer" HeaderText="Billing Customer" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="left"
                                    SortExpression="customername" DataField="customername" HeaderText="Service Customer" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="left"
                                    SortExpression="Completed_Stop" DataField="branchname" HeaderText="branchname" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="left"
                                    SortExpression="stopname" DataField="stopname" HeaderText="stopname" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="left"
                                    SortExpression="locationaddres" DataField="locationaddres" HeaderText="locationaddress" />--%>
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="OldAmount" DataField="OldAmount" HeaderText="OLD Pickup Amount" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="NewAmount" DataField="NewAmount" HeaderText="New Pickup Amount" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="Olddepslipno" DataField="Olddepslipno" HeaderText="Old Deposit Slip No" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="Newdepslipno" DataField="Newdepslipno" HeaderText="New DepositSlip No" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="addedon" DataField="addedon" HeaderText="Added On" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="addedby" DataField="addedby" HeaderText="Added By" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="deletedby" DataField="deletedby" HeaderText="Modified/Deleted By" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="deletedon" DataField="deletedon" HeaderText="Modified/Deleted On" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="action" DataField="action" HeaderText="Action" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </td>
            </tr>
            <%-- <tr id="denaminationDetailtr1" runat="server">
                <td style="height: 250px; width: 100%;" valign="top" align="center">
                    <asp:Label ID="Label1" class="smlheading" Style="margin-left: 10px; font-weight: bold"
                        runat="server" Text="Denomination Details"></asp:Label>
               
                    <div style="margin-bottom: 12pt; vertical-align: top;">
                        <asp:GridView ID="gvDenominationData" runat="server" AutoGenerateColumns="false"
                            CssClass="Grid" Width="100%" DataKeyNames="cdpid" HeaderStyle-BackColor="#eeeeee"
                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found." 
                            GridLines="Both" onrowcreated="gvDenominationData_RowCreated">
                            <AlternatingRowStyle CssClass="grid-alternate-item" />
                            <Columns>
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="9%" SortExpression="sealno" DataField="sealno" HeaderText="Seal No" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn2000" DataField="dsn2000" HeaderText="2000" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn1000" DataField="dsn1000" HeaderText="1000" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn500" DataField="dsn500" HeaderText="500" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn100" DataField="dsn100" HeaderText="100" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn50" DataField="dsn50" HeaderText="50" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn20" DataField="dsn20" HeaderText="20" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn10" DataField="dsn10" HeaderText="10" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn5" DataField="dsn5" HeaderText="5" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn2" DataField="dsn2" HeaderText="2" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsn1" DataField="dsn1" HeaderText="1" />



                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc10" DataField="dsc10" HeaderText="10" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc5" DataField="dsc5" HeaderText="5" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc2" DataField="dsc2" HeaderText="2" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc1" DataField="dsc1" HeaderText="1" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc50" DataField="dsc50" HeaderText="50p" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc25" DataField="dsc25" HeaderText="25p" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc020" DataField="dsc020" HeaderText="20p" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc010" DataField="dsc010" HeaderText="10p" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc05" DataField="dsc05" HeaderText="05p" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="4%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="dsc01" DataField="dsc01" HeaderText="01p" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="11%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="pickupamount" DataField="pickupamount" HeaderText="Pickup Amount" />
                            </Columns>
                        </asp:GridView>
                    </div>
                 
                </td>
            </tr>
            --%>
            <tr id="denaminationDetailtr" runat="server" align="left" style="background: #E3F9F9;">
                <td colspan="5">
                    <%-- <Deno:DenominationUserControl ID="UserDeno" runat="server" />--%>
                    <%--     <asp:UpdatePanel ID="UpdatePanel61" runat="server">
           <ContentTemplate >--%>
                    <table width="100%" id="TableDenomination" runat="server" cellspacing="0" border="0">
                        <tr align="left" id="trSealNoData" runat="server" style="background: #E3F9F9; height: 20px">
                            <td align="left" width="18%" valign="top" colspan="10">
                                Deposit Slip No:&nbsp;
                                <asp:TextBox ID="txtDepSlipNo_PickupNB" TabIndex="24" ReadOnly="true" runat="server"></asp:TextBox>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Seal No:&nbsp;
                                <asp:TextBox ID="txtSealno_PickupNB" TabIndex="29" MaxLength="8" class="AllowNumber"
                                    ReadOnly="true" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr align="left" style="background: #D3D3D3">
                            <td width="5%" class="TdClass1">
                                Notes
                            </td>
                            <td width="10%" class="TdClass1">
                                Deposit Slip
                            </td>
                            <td width="13%" class="TdClass1">
                                Depsoit Slip Amt
                            </td>
                            <td width="13%" class="TdClass1">
                                Physical Count
                            </td>
                            <td width="6%" class="TdClass1">
                                Difference
                            </td>
                            <td width="13%" align="center" class="TdClass1">
                                Coins
                            </td>
                            <td width="10%" class="TdClass1">
                                Deposit Slip
                            </td>
                            <td width="13%" class="TdClass1">
                                Deposit Slip Amt
                            </td>
                            <td width="12%" class="TdClass1">
                                Physical Count
                            </td>
                            <td width="5%" class="TdClass1">
                                Difference
                            </td>
                        </tr>
                        <tr align="left" style="background: #E3F9F9">
                            <td colspan="10">
                                <%--<div style="overflow: auto; height: 360px">--%>
                                <table width="100%" style="height: 357px">
                                    <tr align="left" style="background: #E3F9F9">
                                        <td width="5%">
                                            <asp:Label ID="Label24" Width="55px" runat="server" Text="2000 Rs"></asp:Label>
                                        </td>
                                        <td width="10%">
                                            <asp:TextBox ID="txtTwoThousandRupee" class="AllowNumber" runat="server" Width="80px"
                                                ReadOnly="true" MaxLength="7" TabIndex="30"></asp:TextBox>
                                        </td>
                                        <td width="13%">
                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="lblTwoThousandRupee" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                                runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td width="13%">
                                            <asp:TextBox ID="txtTwoThousandRupee_P" Width="80px" class="AllowNumber" MaxLength="7"
                                                ReadOnly="true" runat="server" TabIndex="41"></asp:TextBox>
                                        </td>
                                        <td width="6%" align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffTwoThousandRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td width="15%">
                                            &nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label10" Width="90px" runat="server" Text="10 Rs(Coins)"></asp:Label>
                                        </td>
                                        <td width="10%">
                                            <asp:TextBox ID="txt10Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="52"></asp:TextBox>
                                        </td>
                                        <td align="center" width="13%">
                                            <asp:TextBox ID="lbl10Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td width="12%">
                                            <asp:TextBox ID="txt10Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="64"></asp:TextBox>
                                        </td>
                                        <td align="center" width="4%">
                                            <asp:TextBox ID="diff10Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td width="5%">
                                            <asp:Label ID="Label1" Width="55px" runat="server" Text="1000 Rs"></asp:Label>
                                        </td>
                                        <td width="10%">
                                            <asp:TextBox ID="txtThousandRupee" class="AllowNumber" runat="server" Width="80px"
                                                ReadOnly="true" MaxLength="7" TabIndex="30"></asp:TextBox>
                                        </td>
                                        <td width="13%">
                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="lblThousandRupee" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                                runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td width="13%">
                                            <asp:TextBox ID="txtThousandRupee_P" Width="80px" class="AllowNumber" MaxLength="7"
                                                ReadOnly="true" runat="server" TabIndex="41"></asp:TextBox>
                                        </td>
                                        <td width="6%" align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffThousandRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label11" Width="82px" runat="server" Text="5 Rs(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt5Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="53"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl5Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt5Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="65"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff5Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;
                                            <asp:Label ID="Label2" Width="55px" runat="server" Text="500 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFiveHundredRupee" Width="80px" class="AllowNumber" MaxLength="7"
                                                ReadOnly="true" runat="server" TabIndex="31"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="lblFiveHundredRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFiveHundredRupee_P" Width="80px" class="AllowNumber" MaxLength="7"
                                                ReadOnly="true" runat="server" TabIndex="42"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffFiveHundredRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label12" Width="82px" runat="server" Text="2 Rs(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt2Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="54"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl2Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt2Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="66"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff2Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;
                                            <asp:Label ID="Label3" Width="55px" runat="server" Text="100 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtHundredRupee" Width="80px" MaxLength="7" class="AllowNumber"
                                                ReadOnly="true" runat="server" TabIndex="32"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblHundredRupee" BackColor="#E3F9F9"
                                                BorderWidth="0px" runat="server" Text="0" Width="80px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtHundredRupee_P" Width="80px" MaxLength="7" class="AllowNumber"
                                                ReadOnly="true" runat="server" TabIndex="43"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffHundredRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label13" Width="82px" runat="server" Text="1 Rs(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt1Coin" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="55"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl1Coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt1Coin_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="67"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff1coin" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label4" Width="45px" runat="server" Text="50 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFiftyRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="33"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblFiftyRupee" BackColor="#E3F9F9"
                                                Width="80px" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFiftyRupee_P" Width="80px" MaxLength="7" class="AllowNumber"
                                                ReadOnly="true" runat="server" TabIndex="44"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffFiftyRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label14" Width="110px" runat="server" Text="50 Paisa(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt50paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="56"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl50paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt50paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="68"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff50paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label5" Width="45px" runat="server" Text="20 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTwentyRupee" class="AllowNumber" Width="80px" MaxLength="7" runat="server"
                                                ReadOnly="true" TabIndex="34"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblTwentyRupee" BackColor="#E3F9F9"
                                                Width="80px" BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTwentyRupee_P" Width="80px" class="AllowNumber" MaxLength="7"
                                                ReadOnly="true" runat="server" TabIndex="45"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffTwentyRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label15" Width="110px" runat="server" Text="25 Paisa(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt25paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="57"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl25paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt25paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="69" Height="22px"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff25paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label6" Width="45px" runat="server" Text="10 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTenRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="35"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblTenRupee" Width="80px" BackColor="#E3F9F9"
                                                BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTenRupee_P" Width="80px" class="AllowNumber" MaxLength="7" runat="server"
                                                ReadOnly="true" TabIndex="46"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffTenRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label16" Width="110px" runat="server" Text="20 Paisa(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt20paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="58"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl20paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt20paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="70"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff20paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label7" Width="40" runat="server" Text="5 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFiveRupee" Width="80px" class="AllowNumber" MaxLength="7" runat="server"
                                                ReadOnly="true" TabIndex="35"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblFiveRupee" Width="80px" BackColor="#E3F9F9"
                                                BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFiveRupee_P" Width="80px" class="AllowNumber" MaxLength="7" runat="server"
                                                ReadOnly="true" TabIndex="47"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffFiveRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label17" Width="110px" runat="server" Text="10 Paisa(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt10paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="59"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl10paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt10paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="71"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff10paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label8" Width="40px" runat="server" Text="2 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTwoRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="37"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblTwoRupee" Width="80px" BackColor="#E3F9F9"
                                                BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTwoRupee_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="48"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffTwoRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;
                                            <asp:Label ID="Label18" Width="100px" runat="server" Text="5 Paisa(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt5paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="60"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl5paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt5paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="72"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff5paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label9" Width="40px" runat="server" Text="1 Rs"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtOneRupee" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="38"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="lblOneRupee" Width="80px" BackColor="#E3F9F9"
                                                BorderWidth="0px" runat="server" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtOneRupee_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="49"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="diffOneRupee" BackColor="#E3F9F9" Width="80px" BorderWidth="0px"
                                                runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;
                                            <asp:Label ID="Label19" Width="100px" runat="server" Text="1 Paisa(Coins)"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt1Paisa" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="61"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="lbl1Paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt1Paisa_P" Width="80px" MaxLength="7" class="AllowNumber" runat="server"
                                                ReadOnly="true" TabIndex="73"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            <asp:TextBox ID="diff1Paisa" Width="80px" BackColor="#E3F9F9" BorderWidth="0px" runat="server"
                                                ReadOnly="true" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td>
                                            <asp:Label ID="Label20" Width="75px" runat="server" Text="Total Notes"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTotalNotes" Width="80px" Enabled="false" runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTotalNotes_P" Width="80px" Enabled="false" runat="server" TabIndex="50"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="TotalNotesPieces_Diff" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                                BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="Label22" Width="75" runat="server" Text="Total Coins"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTotalCoins" Width="80px" Enabled="false" runat="server" TabIndex="62"></asp:TextBox>
                                        </td>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTotalCoins_P" Width="80px" Enabled="false" runat="server" TabIndex="74"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="TotalCoinsPieces_Diff" Width="80px" BackColor="#E3F9F9" Enabled="false"
                                                BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td class="style1">
                                            &nbsp;
                                            <asp:Label ID="Label21" Width="70px" runat="server" Text="Total Amt"></asp:Label>
                                        </td>
                                        <td class="style1">
                                            <asp:TextBox ID="txtTotalNoteAmt" Width="80px" Enabled="false" runat="server" TabIndex="40"></asp:TextBox>
                                        </td>
                                        <td class="style1">
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTotalNoteAmt_P" Width="80px" Enabled="false" runat="server" TabIndex="51"></asp:TextBox>
                                        </td>
                                        <td align="center">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="TotalAmountDifference" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                                BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                        <td class="style1">
                                            <asp:Label ID="Label23" Width="100" runat="server" Text="Total Coin Amt"></asp:Label>
                                        </td>
                                        <td class="style1">
                                            <asp:TextBox ID="txtTotalCoinAmt" Width="80px" Enabled="false" runat="server" TabIndex="63"></asp:TextBox>
                                        </td>
                                        <td class="style1">
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTotalCoinAmt_P" Width="80px" Enabled="false" runat="server" TabIndex="75"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="TotalCoinsamountdifference" Width="80px" BackColor="#E3F9F9" Enabled="false"
                                                BorderWidth="0px" runat="server" ForeColor="red" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr align="left" style="background: #E3F9F9">
                                        <td colspan="10" style="font-weight: bold">
                                            Total Notes:<asp:TextBox ID="lblTotalNotes" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                                BorderWidth="0px" runat="server" Text="0"></asp:TextBox>Total Coins :
                                            <asp:TextBox ID="lblTotalCoins" BackColor="#E3F9F9" Width="80px" Enabled="false"
                                                BorderWidth="0px" runat="server" Text="0"></asp:TextBox>(Dep.) Total Amount:
                                            <asp:TextBox ID="DepositTotalAmount" Width="80px" BackColor="#E3F9F9" BorderWidth="0px"
                                                Text="0" runat="server"></asp:TextBox>(Phy.) Total Amount:<asp:TextBox ID="PhysicalTotalAmount"
                                                    runat="server" BackColor="#E3F9F9" Width="80px" BorderWidth="0px" Text="0"></asp:TextBox>
                                            (Phy.)Shortage:
                                            <asp:TextBox ID="lblShortage" runat="server" BackColor="#E3F9F9" Width="80px" ReadOnly="true"
                                                BorderWidth="0px" Text="0"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                                <%--    </div>--%>
                            </td>
                        </tr>
                    </table>
                    <%--</ContentTemplate>
              <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="RDB_ByDenom_ByAmt" EventName="SelectedIndexChanged" />
              </Triggers>
             </asp:UpdatePanel>--%>
                </td>
            </tr>
            <tr id="snorkelDetailtr" runat="server">
                <td style="height: 250px; width: 100%;" valign="top" align="center">
                    <asp:Label ID="Label25" class="smlheading" Style="margin-left: 10px; font-weight: bold"
                        runat="server" Text="Snorkel Details"></asp:Label>
                    <div style="margin-bottom: 12pt; vertical-align: top;">
                        <asp:GridView ID="gvSnorkelDetail" runat="server" AutoGenerateColumns="false" CssClass="Grid"
                            Width="100%" DataKeyNames="billtocustomer" HeaderStyle-BackColor="#eeeeee" ShowHeaderWhenEmpty="true"
                            EmptyDataText="No Record Found." GridLines="Both">
                            <AlternatingRowStyle CssClass="grid-alternate-item" />
                            <Columns>
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="9%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="stopname" DataField="stopname" HeaderText="Stop Name" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="stopdesc" DataField="stopdesc" HeaderText="Stop Desc" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="12%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="depslipno" DataField="depslipno" HeaderText="Deposit Slip No" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="8%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="Amount" DataField="Amount" HeaderText="Pickup Amount" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="enrtyon" DataField="enrtyon" HeaderText="Enrty On" />
                                <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="SnorkelReadedOn" DataField="SnorkelReadedOn" HeaderText="Snorkel Readed On" />
                                <%--        <asp:BoundField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="snorkelfilename" DataField="snorkelfilename" HeaderText="Snorkel File Name" />--%>
                                <asp:TemplateField HeaderText="Snorkel File Name" SortExpression="snorkelfilename">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="snorkelfilename" runat="server" Text='<%# Eval("snorkelfilename") %>'
                                            Visible="false"></asp:Label>
                                        <asp:LinkButton ID="snorkelfilename1" ForeColor="Blue" runat="server" Text='<%# Eval("snorkelfilename") %>'
                                            OnClick="LinkButton3_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblcr" Font-Names="arial" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <div id="divBackground" class="modal">
        </div>
        <div id="divImage">
            <table style="height: 100%; width: 100%">
                <tr>
                    <td valign="middle" align="center">
                        <img id="imgLoader" alt="" src="images/loader.gif" />
                        <img id="imgFull" alt="" src="" style="display: none; height: 500px; width: 590px" />
                    </td>
                </tr>
                <tr>
                   
                    <td align="center" valign="bottom">
                        <input id="btnClose" type="button" value="Close" onclick="HideDiv()" />
                    </td>
                   
                </tr>
            </table>
        </div>
    </div>
    </form>
</body>
</html>
