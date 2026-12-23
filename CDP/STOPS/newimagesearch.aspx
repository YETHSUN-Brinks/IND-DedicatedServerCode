<%@ Page Language="VB" AutoEventWireup="false" CodeFile="newimagesearch.aspx.vb"
    Inherits="BASS.newimagesearch" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="<%=Application("APPLICATION_PATH")%>/css/styles.css" type="text/css"
        rel="stylesheet">
    <%--  <script src="../Jquery/jquery1.11.js" type="text/javascript"></script>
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
    </style>--%>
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
    <ajaxToolkit:ToolkitScriptManager ID="toolkitScriptManager1" runat="server">
    </ajaxToolkit:ToolkitScriptManager>
    <div>
        <table width="100%">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <asp:Label runat="server" ID="lblheader"></asp:Label>
                </td>
            </tr>
            <%--   <tr>
                <td bgcolor="#0066cc" colspan="2" height="1">
                    <img height="1" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0">
                </td>
            </tr>--%>
            <tr>
                <td valign="top" width="100%" bgcolor="#8caee1" colspan="2" height="1">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td valign="middle">
                                <font face="arial" size="2">
                                    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
                                        href="../default.aspx" title="Home">Home</a></font>&nbsp;
                                    <%-- <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP--%>
                                    <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;View Deposite
                                    Slip&nbsp;</font>
                            </td>
                            <td align="right">
                                <font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="354" colspan="2">
                    <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0">
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td class="smlheading" valign="top" width="10%">
                    Branch
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Billing Customer
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Service Customer
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Date
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Client Code
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="23%">
                    <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" Width="90%" DataTextField="branchname"
                        DataValueField="branchid" AutoPostBack="true">
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="23%">
                    <asp:DropDownList ID="ddlbilltocust" runat="server" CssClass="fr2" Width="90%" DataTextField="billtocustomer"
                        DataValueField="billtocustomerid">
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="23%">
                    <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" Width="90%" DataTextField="customername"
                        DataValueField="customerid">
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:TextBox ID="txtFromdate" CssClass="fr2 " Width="180px" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter To date" ControlToValidate="txtFromdate"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txtFromdate"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>
                <td>
                    <asp:TextBox ID="txtClientcode" runat="server" CssClass="fr2 " Width="180px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                </td>
                <td>
                </td>
                <td>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td class="smlheading" valign="top" width="10%">
                    Dep Slip No
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Stop Id
                </td>
            </tr>
            <tr>
                <td>
                    <asp:TextBox ID="txtDepslipno" CssClass="fr2 " Width="180px" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:TextBox ID="txtstopid" runat="server" CssClass="fr2" Width="180px" MaxLength="10"> </asp:TextBox>
                </td>
                <td colspan="2">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" />
                    <asp:Label ID="lblMsg" runat="server" Font-Size="Smaller" ForeColor="Red"></asp:Label>
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr class="smlheading" valign="top" width="10%" colspan="4">
                <td>
                    <hr />
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr class="smlheading" valign="top" width="10%" colspan="4" bgcolor="#D3D3D3" runat="server" id="headerid">
                <td>
                    <asp:Label ID="Label1" runat="server" Text=" Deposit Slip Photo" Font-Bold="true"></asp:Label>
                </td>
            </tr>
        </table>        
        <div>           
            <a name="this"></a>
            <asp:DataList ID="datalist_paging" runat="server" Width="100%" RepeatColumns="3"
                RepeatDirection="Horizontal" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                BorderStyle="None" ItemStyle-VerticalAlign="Top" Font-Names="verdana" BorderWidth="0 px"
                BorderColor="#ffffff" OnItemDataBound="Item_Bound">
                <HeaderStyle Font-Bold="True" ForeColor="Black" ></HeaderStyle>
                <AlternatingItemStyle CssClass="grid-alternate-item" />
                <ItemStyle CssClass="grid-alternate-item" />
                <HeaderTemplate>
                    Deposit Slip Photo
                </HeaderTemplate>
                <ItemStyle BackColor="White" ForeColor="Black" BorderWidth="2px" />
                <ItemTemplate>
                    <table>
                        <tr>
                            <td>
                                <%-- <image  id="Image1" runat="server" class="imgthumbnail" style="font-size: 12px; width: 150px; height: 200px"
                                alt="Photo awaited. Available shortly" src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'> </image>
                                --%>
                                <asp:ImageButton ID="Image1" runat="server" class="imgthumbnail" Style="font-size: 12px;
                                    width: 150px; height: 150px" alt="Photo awaited. Available shortly" src='<%# Eval("PhotoName").ToString().Replace("103.13.98.87","http://103.13.98.87")%>'
                                    OnClientClick="return LoadDiv(this.src);"></asp:ImageButton>
                                <%--OnClick="Image1_Onclick"--%>
                            </td>
                            <td valign="top">
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Service Customer:</b>
                                <asp:Label ID="lblServicecustomer" runat="server" Font-Size="Smaller" Text='<%# Bind("servicecustomer") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Stop Description:</b>
                                <asp:Label ID="lblStopdescr" Style="vertical-align: top; font-size: smaller;" runat="server"
                                    Text='<%# Bind("stopdesc") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Pickup Date
                                    :</b>
                                <asp:Label ID="lblPickkupdate" runat="server" Font-Size="Smaller" Text='<%# Bind("pickupdate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Pickup Amount:</b>
                                <asp:Label ID="lblPickupamount" Style="vertical-align: top; font-size: smaller;"
                                    runat="server" Text=' <%# Bind("pickupamount","{0:n}") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">City Name:</b>
                                <asp:Label ID="lblCityname" Style="vertical-align: top; font-size: smaller;" runat="server"
                                    Text='<%# Bind("cityname") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Deposit Slip
                                    No:</b>
                                <asp:Label ID="lblDepslipno" runat="server" Font-Size="Smaller" Text='<%# Bind("depslipno") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Account No:</b>
                                <asp:Label ID="lblAccountNo" runat="server" Font-Size="Smaller" Text='<%# Bind("accountno") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Client Code:</b>
                                <asp:Label ID="lblClientcode" runat="server" Font-Size="Smaller" Text='<%# Bind("clientcode") %>'></asp:Label>
                                <br />
                                <b class="imgthumbnail" style="vertical-align: top; font-size: smaller;">Hierarchy Code:</b>
                                <asp:Label ID="lblHierarchycode" runat="server" Font-Size="Smaller" Text='<%# Bind("hierarchycode") %>'></asp:Label>
                            </td>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:DataList>
            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblshow" runat="server" Font-Bold="False" />
                    </td>
                    <td class="wdt">
                        <%--    <a href="#this" id="Firstrecord" onserverclick="First_record" runat="server"><b><<</b></a>--%>
                    </td>
                    <td class="wdt">
                        <a href="#this" id="Previousrecord" onserverclick="Previous_record" runat="server"><b>
                            <</b></a>
                    </td>
                    <td class="wdt">
                        <a href="#this" id="Nextrecord" onserverclick="Next_record" runat="server"><b>></b></a>
                    </td>
                    <td class="wdt">
                        <%--   <a href="#this" id="Lastrecord" onserverclick="Last_record" runat="server"><b>>></b></a>--%>
                    </td>
                </tr>
            </table>
            <asp:Label ID="start_page" Visible="False" runat="server" />
            <asp:Label ID="page_length" Visible="False" runat="server" />
            <asp:Label ID="count_data" Visible="False" runat="server" />
        </div>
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
                        <input id="btnClose" type="button" value="close" onclick="HideDiv()" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </form>
</body>
</html>
