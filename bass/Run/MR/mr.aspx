<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.mr" CodeFile="mr.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Master Run<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Master Run Creation</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">

    <script language="javascript">

        function SelectAll(chkVal, idVal, conName)
        //(this.checked,this.id,'ChkStop')
        {
            var conlength = conName.length;
            var frm = document.forms[0];
            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }
            }
        }


        function getconfirmDelete(chkVal, idVal, conName) {
            var count = 0;
            var conlength = conName.length;
            var frm = document.forms[0];

            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {

                    if (frm.elements[i].checked == true) {
                        count = count + 1;

                    }

                }
            }

            if (count > 0) {
                if (confirm("Do you want to delete the Selected Stops ?") == true)
                    return true;
                else
                    return false;
            }
            else {
                alert("Please Select atleast one stop");
                return false;
            }
        }

        function OpenWindow(flg, did, daid) {

            window.open("AtmTransfer.aspx?flg1=2&flg=" + flg + "&did=" + did + "&daid=" + daid, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=850,height=500;');
            return false;
        }
        //-->
    </script>

    <table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td class="smlheading" valign="top" width="8%">
                            RunNo.
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Day
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Route
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Shift
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Atm Off1(FirstName)
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Atm Off2(FirstName)
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Run Type
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" Visible="False" runat="server"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="txtfname" runat="server" CssClass="fr2" Width="75px"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <%--<asp:TextBox ID="txtday" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>--%>
                            <asp:DropDownList ID="ddlday" runat="server" CssClass="fr2" Width="80px">
                                <asp:ListItem>--Select--</asp:ListItem>
                                <asp:ListItem>1</asp:ListItem>
                                <asp:ListItem>2</asp:ListItem>
                                <asp:ListItem>3</asp:ListItem>
                                <asp:ListItem>4</asp:ListItem>
                                <asp:ListItem>5</asp:ListItem>
                                <asp:ListItem>6</asp:ListItem>
                                <asp:ListItem>7</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtroute" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <%--<asp:TextBox ID="txtshift" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>--%>
                            <asp:DropDownList ID="ddlshift" runat="server" CssClass="fr2" Width="80px">
                                <asp:ListItem>--Select--</asp:ListItem>
                                <asp:ListItem>1</asp:ListItem>
                                <asp:ListItem>2</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtatmoff1" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtatmoff2" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataValueField="branchid"
                                DataTextField="branchname">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <%--<asp:TextBox ID="txtruntype" runat="server" CssClass="fr2"></asp:TextBox>--%>
                            <asp:DropDownList ID="ddlruntype" runat="server" CssClass="fr2" Width="100px" DataTextField="remarks"
                                      DataValueField="runtypeid" >
                                <%--<asp:ListItem>--Select--</asp:ListItem>
                                <asp:ListItem>Daily Run</asp:ListItem>
                                <asp:ListItem>FLM CALL</asp:ListItem>
                                <asp:ListItem>HOLIDAY RUN</asp:ListItem>--%>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" AlternateText="Search"
                                ImageUrl="../../images/search1.gif"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" bgcolor="#ffffff" colspan="2" height="300">
                <asp:DataList ID="dlbc" runat="server" BorderColor="#ffffff" Font-Names="verdana"
                    CellSpacing="0" CellPadding="2" BorderStyle="None" ShowFooter="true" EnableViewState="True"
                    HeaderStyle-BackColor="#eeeeee" HeaderStyle-ForeColor="#ffffff" Width="100%"
                    DataKeyField="masterrunid">
                    <HeaderStyle CssClass="grid-header" Font-Bold="True"></HeaderStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item" BackColor="#eeeeee"></AlternatingItemStyle>
                    <HeaderTemplate>
                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                            <tr>
                                <td align="left" width="17%">
                                    <asp:HyperLink ID="hladd" AccessKey="A" runat="server" Visible='<%#Session("IsAddAllowed")%>'
                                        ImageUrl="../../images/new.gif" Text="Add" NavigateUrl="editmr.aspx?flg=1"></asp:HyperLink>
                                </td>
                                <td valign="top" width="15%">
                                    <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                        OnClick="SortMe" CommandName="branchname"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        OnClick="SortMe" Visible="false" CommandArgument="ibbranch" CausesValidation="False"
                                        CommandName="branchname"></asp:ImageButton>
                                </td>
                                <td valign="top" width="14%">
                                    <asp:LinkButton ID="lbbrunno" runat="server" Text='Run No' CommandArgument="ibbrunno"
                                        CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbrunno" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibbrunno" CausesValidation="False"
                                        CommandName="runno"></asp:ImageButton>
                                </td>
                                <td valign="top" width="11%">
                                    <asp:LinkButton ID="lbbstrtime" runat="server" Text='Start Time' CommandArgument="ibbstrtime"
                                        CommandName="starttime" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbstrtime" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibbstrtime" CausesValidation="False"
                                        CommandName="starttime"></asp:ImageButton>
                                </td>
                                <td valign="top" width="10%">
                                    <asp:LinkButton ID="lbbendtime" runat="server" Text='End Time.' CommandArgument="ibbendtime"
                                        CommandName="endtime" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbendtime" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibbendtime" CausesValidation="False"
                                        CommandName="endtime"></asp:ImageButton>
                                </td>
                                <td valign="top" width="10%">
                                    <asp:LinkButton ID="lbbatmoff1" runat="server" Text='Atm Off1' CommandArgument="ibbatmoff1"
                                        CommandName="atmofficer1empname" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbatmoff1" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibbatmoff1" CausesValidation="False"
                                        CommandName="atmofficer1empname"></asp:ImageButton>
                                </td>
                                <td valign="top" width="10%">
                                    <asp:LinkButton ID="lbbatmoff2" runat="server" Text='Atm Off2' CommandArgument="ibbatmoff2"
                                        CommandName="atmofficer2empname" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbatmoff2" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibbatmoff2" CausesValidation="False"
                                        CommandName="atmofficer2empname"></asp:ImageButton>
                                </td>
                                <td valign="top" width="8%">
                                    <asp:LinkButton ID="LkRunType" runat="server" Text='Run Type' CommandArgument="ibst" CommandName="runtypeid"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibst" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibst" CommandName="runtypeid" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                                </td>
                                <td valign="top" width="4%">
                                    <asp:LinkButton ID="LinkButton1" runat="server" Text='Count'></asp:LinkButton>
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                            <tr>
                                <td valign="top" align="left" width="17%">
                                    <asp:HyperLink ID="hledit" Visible='<%#Session("IsEditAllowed")%>' AccessKey="e"
                                        runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:HyperLink>
                                    <asp:HyperLink ID="hleplus" AccessKey="e" runat="server" ImageUrl="../../images/plus.gif"
                                        Visible='<%# Session("IsAddAtmAllowed")%>'></asp:HyperLink>
                                    <asp:HyperLink ID="hleplus2" AccessKey="e" runat="server" ImageUrl="../../images/plus.gif"
                                        Visible='<%# Session("IsAddStopAllowed")%>'></asp:HyperLink>
                                    <asp:HyperLink ID="hladhoc" AccessKey="e" runat="server" ToolTip="Add AdHoc Atm"
                                        ImageUrl="../../images/plus.gif" Visible='<%# Session("IsAddAdhocATMAllowed")%>'></asp:HyperLink>
                                    <asp:HyperLink ID="helcopy" AccessKey="c" runat="server" NavigateUrl="copymrrun.aspx"
                                        ToolTip="Copy Master Run" ImageUrl="../../images/copy.gif"></asp:HyperLink>
                                    <asp:ImageButton ID="imgcomplete" ImageUrl="../../images/smiley_smile.gif" runat="server"
                                        AlternateText="Complete Master Run" ToolTip="Complete Master Run" CommandName='<%# DataBinder.Eval(Container.DataItem,"masterrunid")%>'
                                        OnClick="completemr" CausesValidation="False" Visible="True"></asp:ImageButton>
                                    <asp:ImageButton ID="cmddel" CommandName="DeleteData" ToolTip="Delete" runat="server" AlternateText="Delete"
                                        Visible='<%#Session("IsDeleteAllowed")%>' ImageUrl="../../images/icon-delete.gif"
                                        EnableViewState="False" CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="ibtransfer" ToolTip="Transfer" CommandName="transfer" Visible='<%#Session("IsAtmTransfer")%>'
                                        runat="server" AlternateText="Transfer Atm" ImageUrl="~/Images/action_forward.gif">
                                    </asp:ImageButton>
                                </td>
                                <td valign="top" align="left" width="15%">
                                    <asp:Label ID="Label6" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.branchname")%>'>
                                    </asp:Label>
                                    <asp:Label ID="lblbrid" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchid")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="14%">
                                    <asp:Label ID="lblgan" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.masterrunid")%>'>
                                    </asp:Label>
                                    <asp:Label ID="lblcomplete" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.iscomplete")%>'>
                                    </asp:Label>
                                    <asp:LinkButton ID="lbgan" runat="server" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>'
                                        CommandName="select">
                                    </asp:LinkButton>
                                </td>
                                <td valign="top" align="left" width="11%">
                                    <asp:Label ID="Label1" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.starttime")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="10%">
                                    <asp:Label ID="Label2" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.endtime")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="10%">
                                    <asp:Label ID="Label3" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.atmofficer1empname")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="10%">
                                    <asp:Label ID="Label4" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.atmofficer2empname")%>'>
                                    </asp:Label>
                                </td>
                                 <td valign="top" align="left" width="8%">
                                    <asp:Label ID="LblRunTypeId" Visible="false" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.runtypeid")%>'> </asp:Label>
                                         <asp:Label ID="LblRunType"  runat="server" CssClass="normalTextSmaller">
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="4%">
                                    <asp:Label ID="lblcnt" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.atmstopcount")%>'>
                                    </asp:Label>
                                </td>
                                <%--<td  valign="top" align="left" width="0%">
                                    <asp:DataList ID="DataList1" runat="server" BorderColor="#ffffff" Font-Names="Verdana"  Visible="true" OnItemCommand= "dlbc1_ItemCommand"
                                                    DataKeyField="masterrunatmid" C1ellSpacing="0"  OnItemDataBound="dlbc1_ItemDataBound"
                                                    DataSource='<%# BindAtmMR(DataBinder.Eval(Container.DataItem, "masterrunid"))%>'
                                                    CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                    HeaderStyle-ForeColor="#ffffff" EnableViewState="true" GridLines="Both">
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td valign="top" width="5%" class="normalTextSmaller">                                                                
                                                                   <asp:ImageButton ID="ibdelete1"   OnClick="Selected_data" 
                                                                    runat="server" AlternateText="Delete" ImageUrl="../../images/icon-delete.gif" >
                                                                    </asp:ImageButton>
                                                                </td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">                                                                    
                                                                    Atm Id / Stop Id</td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">Atm Site</td>
                                                                <td valign="top" align=left width="10%" class="normalTextSmaller">A.T.</td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">Service</td>
                                                                
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td align="center" width="5%">
                                                                
                                                                    <asp:Label runat="server" ID="lblmrid" Text='<%# DataBinder.Eval(Container, "DataItem.masterrunatmid") %>'
                                                                        Visible="false"></asp:Label>
                                                                    <asp:Label ID="lblmraid" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.masterrunid")%>' />
                                                                    <asp:Label ID="lblmeatmid" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.atmid")%>' />
                                                                    <asp:HyperLink ID="hlaedit" runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:HyperLink>&nbsp;&nbsp;
                                                                    <asp:CheckBox  ID = "ChkStop"  runat="server"/>
                                                                   <img src="/images/0x0.gif" width="3" border="0">
                                                                    <asp:Label ID="statmid" CssClass="normalTextSmaller" Visible="False" runat="server"
                                                                     Text='<%# DataBinder.Eval(Container,"DataItem.id")%>' />
                                                                        
                                                                </td>
                                                                 
                                                                <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="lblran" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.atmnumber")%>' />
                                                                </td>
                                                                 <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="Label5" Text='<%# DataBinder.Eval(Container,"DataItem.atmsite")%>'
                                                                        Enabled="True" CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="Left">
                                                                    <asp:Label ID="lblarrivaltime" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.arrivaltime")%>' />
                                                                </td>
                                                                <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="lblmhlock" Text='<%# DataBinder.Eval(Container,"DataItem.servicetype")%>'
                                                                        Enabled="True" CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                                </td>
                                                               
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                   <FooterTemplate>
                                                 
                                                   </FooterTemplate>
                                                </asp:DataList>
                                    </td>--%>
                            </tr>
                        </table>
                    </ItemTemplate>
                    <SelectedItemTemplate>
                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                            <tr>
                                <td valign="top" align="left" width="17%">
                                    <asp:HyperLink ID="hledit1" AccessKey="e" Visible='<%#Session("IsEditAllowed")%>' runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:HyperLink>
                                    <asp:HyperLink ID="hleplus1" AccessKey="e" runat="server" ImageUrl="../../images/plus.gif"
                                        Visible='<%# Session("IsAddAtmAllowed")%>'></asp:HyperLink>
                                    <asp:HyperLink ID="hleplus3" AccessKey="e" runat="server" ImageUrl="../../images/plus.gif"
                                        Visible='<%# Session("IsAddStopAllowed")%>'></asp:HyperLink>
                                    <asp:HyperLink ID="hladhoc1" AccessKey="e" runat="server" ToolTip="Add AdHoc Atm"
                                        ImageUrl="../../images/plus.gif" Visible='<%# Session("IsAddAdhocATMAllowed")%>'></asp:HyperLink>
                                    <asp:HyperLink ID="helcopy1" AccessKey="c" runat="server" NavigateUrl="copymrrun.aspx"
                                        ToolTip="Copy Master Run" ImageUrl="../../images/copy.gif"></asp:HyperLink>
                                    <asp:ImageButton ID="imgcomplete1" ImageUrl="../../images/smiley_smile.gif" runat="server"
                                        AlternateText="Complete Master Run" CommandName='<%# DataBinder.Eval(Container.DataItem,"masterrunid")%>'
                                        OnClick="completemr" CausesValidation="False" Visible="True"></asp:ImageButton>
                                    <asp:ImageButton ID="cmddel1" runat="server" AlternateText="Delete" ImageUrl="../../images/icon-delete.gif"
                                        Visible='<%#Session("IsDeleteAllowed")%>' EnableViewState="False" CausesValidation="False"></asp:ImageButton>
                                    <asp:ImageButton ID="ibtransfer" CommandName="transfer" Visible='<%#Session("IsAtmTransfer")%>'
                                        runat="server" AlternateText="Transfer Atm" ImageUrl="~/Images/action_forward.gif">
                                    </asp:ImageButton>
                                    <asp:Label ID="lblcomplete1" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.iscomplete")%>'>
                                    </asp:Label>
                                    <asp:Label ID="lblgandtlid" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchid")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="15%">
                                    <span class="normalTextSmaller">
                                        <%#DataBinder.Eval(Container.DataItem,"branchname")%>
                                    </span>
                                </td>
                                <td valign="top" align="left" width="15%">
                                    <asp:LinkButton ID="Linkbutton6" runat="server" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>'>
                                    </asp:LinkButton>
                                </td>
                                <td valign="top" align="left" width="12%">
                                    <asp:Label ID="Label8" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.starttime")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="12%">
                                    <asp:Label ID="Label9" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.endtime")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="12%">
                                    <asp:Label ID="Label10" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.atmofficer1empname")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="12%">
                                    <asp:Label ID="Label11" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.atmofficer2empname")%>'>
                                    </asp:Label>
                                </td>
                                <td valign="top" align="left" width="12%">
                                    <asp:Label ID="lblruntypeS" Visible="False" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.runtypeid")%>'>
                                    </asp:Label>
                                    <asp:Label ID="lblruntypeS1"  runat="server" CssClass="normalTextSmaller"></asp:Label>
                                </td>
                                <td valign="top" align="left" width="6%">
                                    <asp:Label ID="lblcnt" Visible="True" runat="server" CssClass="normalTextSmaller"
                                        Text='<%# DataBinder.Eval(Container,"DataItem.atmstopcount")%>'>
                                    </asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" width="100%" colspan="7">
                                    <table cellspacing="2" cellpadding="1" width="100%" bgcolor="#ffffff" border="0">
                                        <tr>
                                            <td width="20%">
                                                &nbsp;
                                            </td>
                                            <td valign="top">
                                                <%--<asp:DataGrid ID="dlbc1"  AllowCustomPaging ="true" runat="server" BorderColor="#ffffff" Font-Names="Verdana"
                                                    DataKeyField="masterrunatmid" CellSpacing="0" 
                                                    DataSource='<%# BindAtmMR(DataBinder.Eval(Container.DataItem, "masterrunid"))%>'
                                                    CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                    HeaderStyle-ForeColor="#ffffff" EnableViewState="True" GridLines="Both" AllowPaging="True" PageSize="25">
                                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                                                    <Columns>
                                                    <asp:TemplateColumn>
                                                                                                       
                                                    <HeaderTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td valign="top" width="5%" class="normalTextSmaller">                                                                
                                                                   <asp:ImageButton ID="ibdelete1"   OnClick="Selected_data" 
                                                                    runat="server" AlternateText="Delete" ImageUrl="../../images/icon-delete.gif" >
                                                                    </asp:ImageButton>
                                                                </td>                                                            
                                                                <td valign="top" width="5%" class="normalTextSmaller">
                                                                </td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">
                                                                    Atm Id / Stop Id</td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">Atm Site</td>
                                                                <td valign="top" align=left width="10%" class="normalTextSmaller">A.T.</td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">Service</td>
                                                                
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    
                                                    <ItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td align="center" width="5%">
                                                                    <asp:Label runat="server" ID="lblmrid" Text='<%# DataBinder.Eval(Container, "DataItem.masterrunatmid") %>'
                                                                        Visible="False"></asp:Label>
                                                                    <asp:CheckBox  ID = "ChkStop"  runat="server"/>
                                                                    <asp:Label ID="lblmraid" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.masterrunid")%>' />
                                                                    <asp:Label ID="lblmeatmid" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.atmid")%>' />
                                                                    <asp:HyperLink ID="hlaedit" runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:HyperLink>&nbsp;&nbsp;
                                                                                                                                      
                                                                    <img src="/images/0x0.gif" width="3" border="0">
                                                                    <asp:Label ID="statmid" CssClass="normalTextSmaller" Visible="False" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container,"DataItem.id")%>' />
                                                                </td>
                                                                 
                                                                <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="lblran" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.atmnumber")%>' />
                                                                </td>
                                                                 <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="Label5" Text='<%# DataBinder.Eval(Container,"DataItem.atmsite")%>'
                                                                        Enabled="True" CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="Left">
                                                                    <asp:Label ID="lblarrivaltime" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.arrivaltime")%>' />
                                                                </td>
                                                                <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="lblmhlock" Text='<%# DataBinder.Eval(Container,"DataItem.servicetype")%>'
                                                                        Enabled="True" CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>                                                  
                                                    </asp:TemplateColumn>
                                                    </Columns>                                                
                                             </asp:DataGrid>--%>
                                                <asp:DataList ID="dlbc1" runat="server" BorderColor="#ffffff" Font-Names="Verdana"
                                                    OnItemCommand="dlbc1_ItemCommand" DataKeyField="masterrunatmid" C1ellSpacing="0"
                                                    OnItemDataBound="dlbc1_ItemDataBound" DataSource='<%# BindAtmMR(DataBinder.Eval(Container.DataItem, "masterrunid"),DataBinder.Eval(Container.DataItem, "runtypeid"))%>'
                                                    CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                    HeaderStyle-ForeColor="#ffffff" EnableViewState="true" GridLines="Both">
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td valign="top" width="5%" class="normalTextSmaller">
                                                                    <asp:ImageButton ID="ibdelete11" CommandName="DeleteData" Visible='<%#Session("IsDeleteAllowed")%>'
                                                                        runat="server" AlternateText="Delete" ImageUrl="../../images/icon-delete.gif">
                                                                    </asp:ImageButton>
                                                                </td>
                                                                <td valign="top" width="2%" class="normalTextSmaller">
                                                                    <asp:CheckBox ID="Chkallbranch" runat="server" CssClass="normalTextSmallerBold" Visible='<%#Session("IsDeleteAllowed")%>'
                                                                        ToolTip="Select All" onclick="javascript:SelectAll(this.checked,this.id,'ChkStop');">
                                                                    </asp:CheckBox>
                                                                </td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">
                                                                    Atm Id / Stop Id
                                                                </td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">
                                                                    Atm Site
                                                                </td>
                                                                <td valign="top" align="left" width="10%" class="normalTextSmaller">
                                                                    A.T.
                                                                </td>
                                                                <td valign="top" width="20%" class="normalTextSmaller">
                                                                    Service
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td align="center" width="5%">
                                                                    <asp:Label runat="server" ID="lblmrid" Text='<%# DataBinder.Eval(Container, "DataItem.masterrunatmid") %>'
                                                                        Visible="false"></asp:Label>
                                                                    <asp:Label ID="lblmraid" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.masterrunid")%>' />
                                                                    <asp:Label ID="lblruntypeid" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.runtypeid")%>' />
                                                                    <asp:Label ID="lblmeatmid" Visible="False" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.atmid")%>' />
                                                                    <asp:HyperLink ID="hlaedit" Visible='<%#Session("IsEditAllowed")%>' runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:HyperLink>
                                                                    &nbsp;&nbsp;
                                                                    <%-- <asp:ImageButton ImageUrl="../../images/icon-delete.gif" runat="server" AlternateText='<%# DataBinder.Eval(Container.DataItem,"id")%>'
                                                                        CommandName='<%# DataBinder.Eval(Container.DataItem,"masterrunatmid")%>' OnClick="MrAtmDelete"
                                                                        CausesValidation="False" ID="ibdelete1" Visible="True"></asp:ImageButton>--%>
                                                                    <img src="/images/0x0.gif" width="1" border="0">
                                                                    <asp:Label ID="statmid" CssClass="normalTextSmaller" Visible="False" runat="server"
                                                                        Text='<%# DataBinder.Eval(Container,"DataItem.id")%>' />
                                                                </td>
                                                                <td valign="top" width="2%" class="normalTextSmaller">
                                                                    <asp:CheckBox ID="ChkStop" Visible='<%#Session("IsDeleteAllowed")%>' runat="server" />
                                                                </td>
                                                                <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="lblran" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.atmnumber")%>' />
                                                                </td>
                                                                <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="Label5" Text='<%# DataBinder.Eval(Container,"DataItem.atmsite")%>'
                                                                        Enabled="True" CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                                </td>
                                                                <td valign="top" width="10%" align="Left">
                                                                    <asp:Label ID="lblarrivaltime" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.arrivaltime")%>' />
                                                                </td>
                                                                <td valign="top" width="20%" align="Left">
                                                                    <asp:Label ID="lblmhlock" Text='<%# DataBinder.Eval(Container,"DataItem.servicetype")%>'
                                                                        Enabled="True" CssClass="normalTextSmaller" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                    </FooterTemplate>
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
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" colspan="5">
                            &nbsp;
                        </td>
                        <td width="60%">
                            <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
                            <asp:Label ID="labmrid" runat="server" Visible="false"></asp:Label>
                        </td>
                        <td width="40%" align="right">
                            <asp:DropDownList ID="ddlpages" runat="server" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="center" colspan="2">
                <!--#Include virtual="../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
