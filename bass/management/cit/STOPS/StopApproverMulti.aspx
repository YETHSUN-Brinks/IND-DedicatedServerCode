<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="StopApproverMulti.aspx.vb" Inherits="BASS.management_cit_STOPS_StopApproverMulti" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">

<script language="javascript" type="text/javascript">

    function SelectAll(CheckBoxControl, DGName) {

        if (CheckBoxControl.checked == true) {         

            var i;
            for (i = 0; i < document.forms[0].elements.length; i++) {
                if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) {
                    alert("show");
                    document.forms[0].elements[i].checked = true;
                }
            }
        }
        else {
            var i;
            for (i = 0; i < document.forms[0].elements.length; i++) {
                if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) {
                    document.forms[0].elements[i].checked = false;
                }
            }
        }
    }


    function SelectDDL(grdid, objid) {

       
        var ddlreason = document.getElementById("ddlreasonall")
        var ddlval = ddlreason.options[ddlreason.selectedIndex].value


        if (parseInt(ddlval) == 0) {
            DGUnSelectAll(grdid, objid)
        } else {
            DGSelectAll(grdid, objid)
        }
    }

    function DGSelectAll(grdid, objid) {

        var ddl;
        var ddlreason;
        var chkbox;
        var i = 3;

        chkbox = document.getElementById(grdid + '_ctl0' + i + '_' + objid);
        ddl = document.getElementById(grdid + '_ctl0' + i + '_ddlreason');
        ddlreason = document.getElementById('ddlreasonall');
        var indx = ddlreason.selectedIndex;

        while (chkbox != null) {
            chkbox.checked = true;
            if (i <= 9) {
                ddl = document.getElementById(grdid + '_ctl0' + i + '_ddlreason');
                ddl.options[indx].selected = true;
                chkbox = document.getElementById(grdid + '_ctl0' + i + '_' + objid);
            }
            else {
                ddl = document.getElementById(grdid + '_ctl' + i + '_ddlreason');
                ddl.options[indx].selected = true;
                chkbox = document.getElementById(grdid + '_ctl' + i + '_' + objid);
            }

            i = i + 1;

            if (i <= 9) {
                chkbox = document.getElementById(grdid + '_ctl0' + i + '_' + objid)

            } else {
                chkbox = document.getElementById(grdid + '_ctl' + i + '_' + objid);
            }
        }

    }

    function DisableErrorOnCheckbox(DgName, objChk) {

        if (objChk.checked == false) {
            var dv;
            dv = document.getElementById('dv');
            var chk = objChk.id.split("_")
            var lblerror = DgName + '_' + chk[1] + '_lblerror'
            //            var objlblerror = document.getElementById(lblerror)
            //            objlblerror.innerText = ''
            dv.style.visibility = 'hidden';
        }
    }






</script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
<%--
<form id="form11" runat="server">--%>
  <div>
        <table  width="100%" border="0" cellpadding="0" cellspacing="0">
             <tr>
                <td colspan="0" bgcolor="#0066cc" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr >
                <td    height="10"  align="left" bgcolor="#117fc0">
                    <asp:Label runat="server" ID="lbltitle" Text="Stops" Font-Bold="true" Font-Size="Medium" ForeColor="White"></asp:Label>
                </td>
            </tr>
              <tr>
                <td colspan="0" bgcolor="#0066cc" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
               <tr>
                <td valign="top" colspan="0">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td class="smlheading" valign="top" width="25%">
                                Billing Customer
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                                City</td>
                            <td class="smlheading" valign="top" width="25%">
                                Stop ID
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                                Stop Name
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="25%" style="padding-right: 20px;">
                                <asp:DropDownList ID="ddlbillingcust" DataTextField="billtocustomer" DataValueField="billtocustomerid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="25%" style="padding-right: 20px;">
                                <asp:DropDownList ID="ddlcityname" DataTextField="cityname" DataValueField="cityid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>&nbsp;
                            </td>
                            <td valign="top" width="25%">
                                <asp:TextBox runat="server" ID="txtstopid" CssClass="fr4"></asp:TextBox>
                            </td>
                            <td valign="top" width="25%">
                                <asp:TextBox runat="server" ID="txtstopname" CssClass="fr4"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="25%">
                                Branch
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                                Customer
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                            </td>
                            <td class="smlheading" valign="top" width="25%">
                                <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="25%">
                                <asp:DropDownList runat="server" ID="ddlbranch" AutoPostBack="true" CssClass="fr2"
                                    DataTextField="branchname" DataValueField="branchid">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="25%">
                                <asp:DropDownList ID="ddlcustomer" DataTextField="customername" DataValueField="customerid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>&nbsp;
                            </td>
                            <td valign="top" width="25%">
                            </td>
                            <td valign="top" width="25%">
                                <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                    AlternateText="Search" AccessKey="S"></asp:ImageButton>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
           
          <tr>
                <td align="left" height="300" valign="top" colspan="0" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dgApprovestop" runat="server" Width="100%" DataKeyField="stopid"
                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                        BorderWidth="0 px" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana"
                        AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlHeading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-first-item" Width="10%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkall" AutoPostBack="true"  OnCheckedChanged="chkall_changed"  runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                    <asp:Button ID="btnApproveg" CommandName="Approve" runat="server" Visible='<%#Session("IsApproveAllowed")%>' Text="Approve"  /> 
                                    <asp:Button ID="btnrejectg" CommandName="Reject" runat="server" Visible='<%#Session("IsRejectAllowed")%>' Text="Reject"  /> 
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="8%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbrachname" runat="server" Text='Branch' CommandArgument="ibbranchname"
                                        CommandName="branchname" OnClick="sortme" ></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CausesValidation="False" 
                                       ></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                        Visible="True" />
                                  
                                    <asp:Label ID="lblstatusid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'
                                        Visible="false" />
                                         <asp:Label ID="lbltakeoverdate" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.takeoverdate")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="7%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbstopname" runat="server" Text='Stop ID' CommandArgument="ibstopname"
                                        CommandName="stopname" OnClick="sortme" ></asp:LinkButton>
                                    <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CausesValidation="False"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstopname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbdesc" runat="server" Text='Stop Name' CommandArgument="ibdesc"
                                        CommandName="stopname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibdesc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false"  CausesValidation="False"
                                        ></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstopdesc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopdesc")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbloc" runat="server" Text='Location' CommandArgument="ibloc"
                                        CommandName="locationname" OnClick="sortme" ></asp:LinkButton>
                                    <asp:ImageButton ID="ibloc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false"  CausesValidation="False" ></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="hdnloc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locationaddres")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="8%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcityname" runat="server" Text='City' CommandArgument="ibcityname"
                                        CommandName="cityname" OnClick="sortme"    ></asp:LinkButton>
                                    <asp:ImageButton ID="ibcityname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CausesValidation="False"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cityname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                     
                         
                        </Columns>
                    </asp:DataGrid>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" width="100%">
                    <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                </td>
            </tr>
                <tr>
                <td colspan="2" width="100%">
                    <%-- <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                        DisplayMode="BulletList"></asp:ValidationSummary>--%>
                    <div id="dv" style="visibility: hidden;">
                        <font size="2" color="red">We have found following Errors</font><br />
                        <br />
                        <font size="2" color="red">* Please select reject reason.</font><br />
                    </div>
                </td>
            </tr>
              <tr>
                <td valign="middle" width="100%" colspan="0">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td  width="3%" align="center">
                                 <asp:Button ID="Button1" runat="server" Text="Approve"  />
                            </td>
                              <td width="4%" align="left">
                               <asp:Button ID="btnSubmitexit" runat="server" Text="Approve&Exit"  />                                                         
                            </td>
                             <td width="10%" align="left">
                                <asp:Button ID="btncancel" Visible="false" runat="server" Text="Cancel" OnClientClick="javascript:window.close();" />
                            </td>
                             <td width="5%" align="left">
                                <asp:Button ID="rejectbtn" runat="server" Text="Reject" Visible="false" />
                            </td>
                          
                            <td width="7%" align="left">
                                <asp:Button ID="Button2" runat="server" Text="Reject&Exit" Visible="false"  />                          
                            </td>
                           
                        </tr>
                        <tr>
                            <td colspan="7" class="normalTextBigBold" align="center">
                                <asp:Label ID="lblmessage" runat="server"></asp:Label>
                            </td>
                        </tr>
                        
                    </table>
                </td>
            </tr>
        </table>
    </div>
<%-- </form>--%>
</asp:Content>

