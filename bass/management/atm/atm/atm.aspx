<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atm" CodeFile="atm.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" MaintainScrollPositionOnPostback="true" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;E-Masters
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Machine/Stop&nbsp;
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Machine Details</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <asp:ScriptManagerProxy runat="server">
    </asp:ScriptManagerProxy>
    <script type="text/javascript">

        function CheckVisibility(radioButtonList) {


            for (var i = 0; i < radioButtonList.rows.length; i++) {

                //                if (radioButtonList.rows[i].cells[0].firstChild.checked)
                //                 {

                //                    alert(radioButtonList.rows[i].cells[0].firstChild.value);

                //                }
                //                if (radioButtonList.rows[i].cells[1].firstChild.checked) {

                //                    alert(radioButtonList.rows[i].cells[1].firstChild.value);

                //                }

                if (radioButtonList.rows[i].cells[0].firstChild.checked) {
                    //  alert(radioButtonList.rows[i].cells[0].firstChild.value); 
                    document.getElementById("<%=registrationtimeid.ClientID %>").style.display = "none"
                    document.getElementById("<%=AccessReasonID.ClientID %>").style.display = "none"
                    //  document.getElementById("<%= txtAF.ClientID %>").value = "";
                    //  document.getElementById("<%= txtAT.ClientID %>").value = "";
                    ;

                }
                if (radioButtonList.rows[i].cells[1].firstChild.checked) {
                    //  alert(radioButtonList.rows[i].cells[1].firstChild.value);
                    document.getElementById("<%=registrationtimeid.ClientID %>").style.display = "";
                    document.getElementById("<%=AccessReasonID.ClientID %>").style.display = ""
                    //   document.getElementById("<%= txtAF.ClientID %>").value = "";
                    //   document.getElementById("<%= txtAT.ClientID %>").value = "";


                }
            }


        }
        function CheckVisibilityvb() {

            var radiolist = document.getElementById('<%= rdbtnOpen.ClientID %>');
            var radiolist_List = document.getElementsByTagName('input');

            // alert(radiolist_List.length);
            for (var i = 0; i < radiolist_List.length; i++) {

                if (radiolist_List[i].checked == true) {
                    document.getElementById("<%=registrationtimeid.ClientID %>").style.display = "none"
                    document.getElementById("<%=AccessReasonID.ClientID %>").style.display = "none"
                    //    document.getElementById("<%= txtAF.ClientID %>").value = "";
                    //    document.getElementById("<%= txtAT.ClientID %>").value = "";


                }


            }

        }
        function CheckVisibilityvb1() {

            var radiolist = document.getElementById('<%= rdbtnOpen.ClientID %>');
            var radiolist_List = document.getElementsByTagName('input');

            //alert(radiolist_List.length);
            for (var i = 0; i < radiolist_List.length; i++) {

                if (radiolist_List[i].checked == true) {
                    document.getElementById("<%=registrationtimeid.ClientID %>").style.display = "";
                    document.getElementById("<%=AccessReasonID.ClientID %>").style.display = ""
                    //  document.getElementById("<%= txtAF.ClientID %>").value = "";
                    //  document.getElementById("<%= txtAT.ClientID %>").value = "";


                }

            }

        }
        function Reset() {
            document.getElementById("<%= txtAF.ClientID %>").value = "";
            document.getElementById("<%= txtAT.ClientID %>").value = "";
            document.getElementById("<%= DivId.ClientID %>").style.display = "none";
        }
        function MyFunction() {
            var retval = true;
            var radiolist = document.getElementById('<%= rdbtnOpen.ClientID %>');
            var ddlreason = document.getElementById('<%= DDLAccessReason.ClientID %>');
            var drptime = document.getElementById('<%= drptime.ClientID %>');
            var drptime2 = document.getElementById('<%= drptime2.ClientID %>');
            var radiolist_List = document.getElementsByTagName('input');
            var rdbtn;
            //alert(radiolist.value);
            // alert(ddlreason.value);
            for (var i = 0; i < radiolist_List.length; i++) {

                if (radiolist_List[i].type === "radio" && radiolist_List[i].value == 0 && radiolist_List[i].checked == true) {

                    if (document.getElementById("<%= txtAF.ClientID %>").value == "" || document.getElementById("<%= txtAF.ClientID %>").value == "00:00") {
                        alert("Please Enter closing from time");
                        retval = false;
                        break;
                    }
                    if (document.getElementById("<%= txtAT.ClientID %>").value == "" || document.getElementById("<%= txtAT.ClientID %>").value == "00:00") {
                        alert("Please Enter proper closing to time");
                        retval = false;
                        break;

                    }
                }

                if (radiolist_List[i].checked == true) {
                    rdbtn = radiolist_List[i].value;
                }

            }
            if (ddlreason.value == 0 && rdbtn == 0) {

                alert("Please Select Access Reason");
                retval = false;
            }
            if (retval == true) {


                nm = rdbtn + "^" + document.getElementById("<%= txtAF.ClientID %>").value + "^" + document.getElementById("<%= txtAT.ClientID %>").value + "^" + ddlreason.value + "^" + document.getElementById('<%= lblAtmNumber.ClientID %>').innerHTML + "^" + drptime.value + "^" + drptime2.value;
                //    alert(nm);
                PageMethods.Check(nm, onsucess, onError1);
                function onsucess(results) {
                    document.getElementById("<%= lblMsg.ClientID %>").style.display = "";
                    document.getElementById("<%= lblMsg.ClientID %>").innerHTML = results;

                }
            }
            function onError1(Error) {
                alert('Error Occur');
            }
        }
        function showCoords(e) {
            var posx = 0;
            var posy = 0;
            if (!e) var e = window.event;
            if (e.pageX || e.pageY) {
                posx = e.pageX;
                posy = e.pageY;
            }
            if (e.clientX || e.clientY) {
                posx = e.clientX;
                posy = e.clientY;
            }
            alert(posx);
            alert(posy);
            document.getElementById("<%= hdnleft.ClientID %>").value = posx + "px";
            document.getElementById("<%= hdntop.ClientID %>").value = posy + "px";
            document.getElementById("<%= DivId.ClientID %>").style.left = posx;
            document.getElementById("<%= DivId.ClientID %>").style.top = posy;

        }
    </script>
    <style type="text/css">
        .modalBackground
        {
            font-size: medium background-color: Gray;
            filter: alpha(opacity=80);
            opacity: 0.8;
            z-index: 10000;
        }
    </style>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="16%">
                            ATM ID
                        </td>
                        <td class="smlheading" valign="top" width="16%">
                            Cust ATM ID
                        </td>
                        <td class="smlheading" valign="top" width="16%">
                            FLM Branch
                        </td>
                        <td class="smlheading" valign="top" width="16%">
                            Customer
                        </td>
                        <td class="smlheading" valign="top" width="16%">
                            Status
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="txtatmid" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtCustAtmid" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid" >
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbank" DataTextField="customername" DataValueField="customerid"
                                runat="server" CssClass="fr4">
                            </asp:DropDownList>
                            &nbsp;
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlstatus" DataTextField="statusname" DataValueField="statusid"
                                runat="server" CssClass="fr4">
                            </asp:DropDownList>
                            &nbsp;
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="16%">
                            Stop Type
                        </td>
                        <td class="smlheading" valign="top" width="16%">
                            Sla Type
                        </td>

                          <td class="smlheading" valign="top" width="16%">
                           Dropbox Pickup
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlStopType" DataTextField="stoptypename" DataValueField="stoptypeid"
                                runat="server" CssClass="fr4">
                            </asp:DropDownList>
                            &nbsp;
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlSlaType" runat="server" CssClass="fr4">
                                <asp:ListItem Value="0">--select--</asp:ListItem>
                                <asp:ListItem Value="Daily">Daily Replenishment/EOD</asp:ListItem>
                                <asp:ListItem Value="NONDaily">Indent Based</asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                        </td>

                         <td valign="top">
                            <asp:DropDownList ID="ddldropboxpickup" runat="server" CssClass="fr4">
                                <asp:ListItem Value=2>--Select--</asp:ListItem>
                                <asp:ListItem Value=1>Yes</asp:ListItem>
                                <asp:ListItem Value=0>No</asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
            <tr>
                <td align="left" height="300" valign="top" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dgatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" DataKeyField="atmid" ShowFooter="true" AutoGenerateColumns="False"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                        AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="16%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="16%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='editatm.aspx?flg=1'
                                        ImageUrl="../../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.atmid")%>'></asp:Label>
                                    <asp:HyperLink ID="hledit" AccessKey="E" Visible='<%#Session("IsEditAllowed")%>'
                                        runat="server" onclick="Reset()" ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                    <asp:HyperLink ID="hllock" Visible='<%#Session("IsEditAllowed")%>' AccessKey="L"
                                        runat="server" onclick="Reset()" NavigateUrl='editatmlock.aspx?flg=1' ImageUrl="../../../images/closelock.GIF"></asp:HyperLink>
                                    <asp:HyperLink runat="server" onclick="Reset()" ID="hlaccess" ImageUrl="../../../Images/a.gif"
                                        ToolTip='ATM Accessories'></asp:HyperLink>
                                    <asp:HyperLink ID="hlview" onclick="Reset()" runat="server" ImageUrl="../../../Images/icon_detail.gif"></asp:HyperLink>
                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                        CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/plus.gif"
                                        AlternateText="Plus" ToolTip="Modify Site Restriction Time" CommandArgument='<%#DataBinder.Eval(Container, "DataItem.atmid")%>'
                                        CommandName="Plus" CausesValidation="False" ID="ImageButtonPlus" Visible='<%#Session("isSiteRestrication")%>'>
                                    </asp:ImageButton>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                        CommandName="atmnumber" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibatmid" CausesValidation="False" CommandName="atmnumber"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                        Visible="True" />
                                    <asp:Label ID="lblstatusid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="25%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="25%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcash" runat="server" Text='Atm Site' CommandArgument="ibcash"
                                        CommandName="atmsite" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcash" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibcash" CausesValidation="False" CommandName="atmsite"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcash" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmsite")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcustomername" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                        CommandName="customername" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibcustomername" CausesValidation="False" CommandName="customername"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbranch" runat="server" Text='FLM Branch' CommandArgument="ibbranch"
                                        CommandName="flmbranchname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="flmbranchname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.flmbranchname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbstatus" runat="server" Text='Status' CommandArgument="ibstatus"
                                        CommandName="statusname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibstatus" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibstatus" CausesValidation="False" CommandName="statusname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstatus" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid>
                    <asp:Button ID="btnShowPopup" runat="server" Style="display: none" />
                    <%-- <asptool:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnShowPopup" PopupControlID="pnlpopup"

CancelControlID="btnCancel"  RepositionMode ="RepositionOnWindowResizeAndScroll" >

</asptool:ModalPopupExtender>--%>
                    <div id="DivId" runat="server" style="display: none; position: absolute; top: 350px;
                        left: 500px; z-index: 100">
                        <asp:Panel ID="pnlpopup" runat="server" Height="220px" Width="500px" Style="display: block;">
                            <table cellspacing="0" cellpadding="0" border="0" class="tan-border" style="border: Solid 3px #8caee1;
                                width: 100%; height: 70%">
                                <tr style="background-color: #8caee1; width: 100%">
                                    <td colspan="3" style="width: 100%; height: 10%; color: White; font-weight: bold;
                                        font-size: larger" align="left">
                                        ATM Site Ristriction Details
                                    </td>
                                </tr>
                                <tr>
                                    <td class="normalTextSmallerBold" valign="middle" width="30%">
                                        Atm Number:
                                    </td>
                                    <td colspan="2" width="70%">
                                        <asp:Label ID="lblAtmNumber" runat="server" CssClass="normalTextSmallerBold" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="normalTextSmallerBold" valign="middle" width="30%">
                                        Open 24*7
                                    </td>
                                    <td colspan="2" valign="middle" bgcolor="#eeeeee" width="70%">
                                        <asp:RadioButtonList ID="rdbtnOpen" class="smlheading" Onclick="CheckVisibility(this);"
                                            RepeatDirection="Horizontal" runat="server">
                                            <asp:ListItem Text="Yes" Value="1" />
                                            <asp:ListItem Text="No" Value="0" />
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr id="registrationtimeid" runat="server">
                                    <td class="normalTextSmallerBold" valign="middle" width="30%">
                                        Site Ristriction Time:
                                    </td>
                                    <td colspan="3" class="smlheading" valign="top" width="70%">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblAF" runat="server" CssClass="normalTextSmallerBold" Text="From : "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAF" runat="server" CssClass="fr2" MaxLength="5" Width="50" Text=" "></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="reqavtf" runat="server" Visible="false" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter available from time" ControlToValidate="txtAF"
                                                        Text=" "></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="regtxtAF" runat="server" ControlToValidate="txtAF"
                                                        Display="Dynamic" CssClass="normalTextSmaller" ErrorMessage="Please Enter time in proper format"
                                                        ValidationExpression="^((([0]?[1-9]|1[0-2])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?( )?)
|(([0]?[0-9]|1[0-9]|2[0-3])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?))$"></asp:RegularExpressionValidator>
                                                    &nbsp;
                                                    <asp:DropDownList ID="drptime" runat="server">
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblAT" runat="server" CssClass="normalTextSmallerBold" Text="To : "></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAT" runat="server" CssClass="fr2" MaxLength="5" Width="50" Text=" "></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="reqvtot" Visible="false" runat="server" CssClass="normalTextSmaller"
                                                        Display="Dynamic" ErrorMessage="Please enter available To time" ControlToValidate="txtAT"> </asp:RequiredFieldValidator>&nbsp;
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtAT"
                                                        Display="Dynamic" CssClass="normalTextSmaller" ErrorMessage="Please Enter time in proper format"
                                                        ValidationExpression="^((([0]?[1-9]|1[0-2])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?( )?)
|(([0]?[0-9]|1[0-9]|2[0-3])(:|\.)[0-5][0-9]((:|\.)[0-5][0-9])?))$"></asp:RegularExpressionValidator>
                                                    <asp:DropDownList ID="drpTime2" runat="server">
                                                        <%-- <asp:ListItem Text="AM" Value="1"></asp:ListItem><asp:ListItem Text="PM" Value="2">
 </asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    &nbsp;
                                                    <%-- <asp:CustomValidator CssClass="normalTextSmaller" runat="server" ID="custValidtxtstarttm"
                                                        OnServerValidate="ServerVal2" Display="None" ErrorMessage="Please select 'from time' in correct format [AM/PM]"
                                                        EnableClientScript="true"> </asp:CustomValidator>
                                                    <asp:CustomValidator CssClass="normalTextSmaller" runat="server" ID="CustomValidator1"
                                                        OnServerValidate="ServerVal3" Display="None" ErrorMessage="Please select 'to time' in correct format [AM/PM]"
                                                        EnableClientScript="true"> </asp:CustomValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="AccessReasonID" runat="server">
                                    <td class="normalTextSmallerBold" valign="middle" width="30%">
                                        Access Reason:
                                    </td>
                                    <td bgcolor="#eeeeee" width="70%">
                                        <asp:DropDownList ID="DDLAccessReason" runat="server" DataTextField="rejectedreason"
                                            DataValueField="rejectedreasonid" CssClass="fr2">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td width="30%">
                                        &nbsp;
                                    </td>
                                    <td colspan="2" align="left">
                                        <input id="Button2" type="button" style="width: 60" onclick="MyFunction()" value="Save" />
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <input id="btnCancel" type="button" style="width: 60" onclick="Reset()" value="Cancel" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <center>
                                            <asp:Label ID="lblMsg" ForeColor="Blue" Style="display: none" runat="server" Text="Label"></asp:Label></center>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </div>
                </td>
            </tr>
            <tr>
                <td valign="top" width="100%">
                    <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                        HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td align="center" width="100%">
                    <!--#Include virtual="../../../includes/hotkeylist.inc"-->
                </td>
            </tr>
    </table>
    <asp:HiddenField ID="hdntop" runat="server" />
    <asp:HiddenField ID="hdnleft" runat="server" />
</asp:Content>
