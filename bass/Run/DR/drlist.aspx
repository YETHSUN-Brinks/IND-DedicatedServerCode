<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.drlist" CodeFile="drlist.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register Src="~/Controls/PopMessageControl.ascx" TagName="PopMessageControl"
    TagPrefix="uc1" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Daily Run<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Daily Run Finalization</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script src="../../Js/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../../Js/jquery-ui-1.8.17.custom.min.js" type="text/javascript"></script>
    <link href="../../content/themes/redmond/jquery-ui-1.8.17.custom.css" rel="stylesheet"
        type="text/css" />
    <script language="javascript" type="text/javascript">


        function bselectChange(objcontrol, objcontrolToPopulate, objText, objValue, objComper) {
            //alert("okssssssssss")
            var mybr;
            var z;
            // Empty the second drop down box of any choice		 
            for (var q = objcontrolToPopulate.options.length; q >= 0; q--) objcontrolToPopulate.options[q] = null;
            if (objcontrol.name == "ddlbranch") { }
            // ADD Default Choice - in case there are no values
            //  =================
            mybr = document.createElement("option");
            mybr.value = "0";
            mybr.text = "--Select--";
            objcontrolToPopulate.add(mybr);
            // Now loop through the array of individual items
            // Any containing the same child id are added to
            // the second dropdown box

            for (z = 0; z < objValue.length; z++) {
                if (objComper[z] == objcontrol.value) {
                    //alert(bGroupArray[z] +"=="+ objcontrol.value )
                    mybr = document.createElement("option");
                    mybr.value = objValue[z];
                    mybr.text = objText[z];
                    objcontrolToPopulate.add(mybr);
                }
            }
        }


        function CheckValidate(ddl1id, ddl2id, ddlveid, ddl1sel, ddl2sel, ddlvehsel) {
            var ddlch1 = ddl1id.options[ddl1id.selectedIndex].value;
            var ddlch2 = ddl2id.options[ddl2id.selectedIndex].value;
            //      var ddlvech = ddlveid.options[ddlveid.selectedIndex].value;

            if (ddlch1 != ddl1sel) {
                //alert(1);
                alMessage("First ATM Officer");
                // alert("Route can not be finalized because ATM Officer1 is changed. Please Save this change before Finalizing Route." );
                return false;

            }
            if (ddlch2 != ddl2sel) {
                alMessage("Second ATM Officer");
                //alert("Route can not be finalized because ATM Officer2 is changed. Please Save this change before Finalizing Route." );
                return false;

            }
            //       if(ddlvech != ddlvehsel)
            //      {
            //      alMessage("Vehicle");
            //     //alert("Route can not be finalized because Vehicle is changed. Please Save this change before Finalizing Route" );
            //      return false;

            //}
            return true;
        }


        function alMessage(str) {
            alert("Route can not be complete because " + str + " is changed. Please Save this change before completing Route");
        }

        function CheckOff(ddl1, ddl2) {
            var ddlsel1 = ddl1.options[ddl1.selectedIndex].value;
            var ddlsel2 = ddl2.options[ddl2.selectedIndex].value;

            if (ddlsel1 == 0) {
                ddl1.focus();
                alert("Please Select First ATM Offficer");
                return false;
            }


            if (ddlsel1 == ddlsel2) {
                alert("ATM Officer Can't be Same");
                return false;
            }
            return true;

        }

        function OpenAssignAtmO(PageName, id, indx, atmo1, atmo2, bid, hdnemp1id, hdnemp2id, atmo1id, atmo2id, ramt, brname) {
            window.open(PageName + "?id=" + id + "&indx=" + indx + "&atmo1=" + atmo1 + "&atmo2=" + atmo2 + "&bid=" + bid + "&hdnemp1id=" + hdnemp1id + "&hdnemp2id=" + hdnemp2id + "&atmo1id=" + atmo1id + "&atmo2id=" + atmo2id + "&ramt=" + ramt + "&brname=" + brname, '', 'top=300,left=300,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,titlebar=0,width=1000,height=200;');
            return false;
        }

        function OpenWindow(flg, id, obj) {
            window.open("drmultipleamt.aspx?flg=" + flg + "&id=" + id + "&obj=" + obj, '', 'top=30,left=50,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,titlebar=0,width=1000,height=900;');
            return false;
        }
        function OpenWindow1(flg, did, daid) {
            window.open("AtmTransfer.aspx?flg1=1&flg=" + flg + "&did=" + did + "&daid=" + daid + "&isFinalized=1", '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=850,height=500;');
            return false;
        }
    </script>
    <%--  <asp:HiddenField ID="hdnrplpopup" runat="server" />--%>
    <div id="Div1">
        <div style="width: 100%; text-align: left">
            <table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">
                <tr>
                    <td valign="top" bgcolor="#ffffff" colspan="2" height="1">
                        <img height="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0">
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <table cellspacing="2" cellpadding="0" width="100%" border="0">
                            <tr>
                                <td class="smlheading" valign="top" width="18%" align="left">
                                    Run Date
                                </td>
                                <td class="smlheading" valign="top" width="8%" align="left">
                                    RunNo.
                                </td>
                                <td class="smlheading" valign="top" width="8%" align="left">
                                    Day
                                </td>
                                <td class="smlheading" valign="top" width="8%" align="left">
                                    Route
                                </td>
                                <td class="smlheading" valign="top" width="8%" align="left">
                                    Shift
                                </td>
                                <td class="smlheading" valign="top" width="10%" align="left">
                                    Branch
                                </td>
                                <td class="smlheading" valign="top" width="20%" align="left" >
                                  Run Type
                                </td>
                                <td>
                                    <asp:Label ID="lblsearch" runat="server" Width="88px" Visible="False"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="smlheading" valign="top" width="18%">
                                    <asp:TextBox ID="txtrundate" runat="server" Width="80%" CssClass="fr2"></asp:TextBox>
                                    <asp:Label ID="lblmessage" runat="server"></asp:Label>
                                    <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                        ControlToValidate="txtrundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                        ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                                    </asp:RegularExpressionValidator>
                                </td>
                                <td valign="top">
                                    <asp:TextBox ID="txtrunno" runat="server" CssClass="fr2" Width="75px"></asp:TextBox>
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
                                <td class="smlheading" valign="top" width="20%">
                                    <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" DataValueField="branchid"
                                        CssClass="fr2">
                                    </asp:DropDownList>
                                </td>
                                 <td valign="top">
                                        <asp:DropDownList ID="ddlRunType" runat="server" CssClass="fr4" DataTextField="runtype"
                                            DataValueField="runtypeid">
                                        </asp:DropDownList>
                                </td>

                                <td class="smlheading" valign="top" width="20%">
                                    <asp:DropDownList ID="ddltype" Visible="False" runat="server" CssClass="fr2">
                                        <asp:ListItem Value="1">ATM</asp:ListItem>
                                        <asp:ListItem Value="2">CIT</asp:ListItem>
                                        <asp:ListItem Value="3">D & J</asp:ListItem>
                                        <asp:ListItem Value="4">G & S</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:ImageButton ID="ibsearch" runat="server" ImageUrl="../../Images/search1.gif"
                                        AccessKey="s"></asp:ImageButton>
                                        <asp:HiddenField ID="HdnBranchid" Value="0" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top" bgcolor="#ffffff" colspan="2" height="1">
                        <img height="1" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" />
                    </td>
                </tr>
                <%--  <tr>
                    <td valign="top" bgcolor="#000000" colspan="2" height="1">
                        <img height="1" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0">
                    </td>
                </tr>--%>
                <tr>
                    <td>
                        <asp:DataList ID="dlbc" Width="100%" BorderColor="#ffffff" Font-Names="verdana" CellSpacing="0"
                            CellPadding="2" BorderStyle="None" ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee"
                            HeaderStyle-ForeColor="#ffffff" runat="server" DataKeyField="dailyrunid">
                            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                            <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                            <HeaderTemplate>
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td width="15%" valign="top" align="left">
                                            <asp:HyperLink ID="hladd" AccessKey="A" Visible='<%#Session("IsAddAllowed")%>' runat="server"
                                                ImageUrl="../../images/new.gif" Text="Add" ToolTip="Add" NavigateUrl="adddr.aspx?flg=1"></asp:HyperLink>
                                            <asp:ImageButton ID="ibaddmul" runat="server" ImageUrl="../../Images/copy.GIF" ToolTip="Add Multiple Amount" />
                                        </td>
                                        <td width="13%" valign="top" align="left">
                                            <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                                CommandName="BranchName" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="BranchName"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <td width="5%" valign="top" align="left">
                                            <asp:LinkButton ID="lbrunno" runat="server" Text='RunNo' CommandArgument="ibrunno"
                                                CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ibrunno" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                Visible="false" CommandArgument="ibrunno" CausesValidation="False" CommandName="runno"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <td width="10%" valign="top" align="left">
                                            <asp:LinkButton ID="lbrout" runat="server" Text='RunAmt.' CommandArgument="ibrout"
                                                CommandName="BranchName" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ibrout" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                Visible="false" CommandArgument="ibrout" CausesValidation="False" CommandName="BranchName"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <%-- Changes done on 10-11-2008 by Santosh-- (Start)--%>
                                        <td width="8%" valign="top" align="left">
                                            <asp:LinkButton ID="lnkrundate" runat="server" Text='Run Date' CommandArgument="ibrout"
                                                CommandName="rundate" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ImageButton1" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                Visible="false" CommandArgument="ibrout" CausesValidation="False" CommandName="BranchName"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <%-- Changes done on 10-11-2008 by Santosh --(End)--%>
                                        <td width="5%" valign="top" align="left">
                                            <asp:LinkButton ID="lbsttime" runat="server" Text='S.T' CommandArgument="ibsttime"
                                                OnClick="SortMe" CommandName="starttime"></asp:LinkButton>
                                            <asp:ImageButton ID="ibsttime" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                                Visible="false" CommandArgument="ibsttime" CausesValidation="False" CommandName="starttime"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <td width="5%" valign="top" align="left">
                                            <asp:LinkButton ID="lbendtime" runat="server" Text='E.T' CommandArgument="ibendtime"
                                                OnClick="SortMe" CommandName="endtime"></asp:LinkButton>
                                            <asp:ImageButton ID="ibendtime" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                Visible="false" CommandArgument="ibendtime" CausesValidation="False" CommandName="endtime"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <td width="15%" valign="top" align="left">
                                            <asp:LinkButton ID="lbatmoff1" runat="server" Text='AtmOff1' CommandArgument="ibatmoff1"
                                                CommandName="fname" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ibatmoff1" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                Visible="false" CommandArgument="ibatmoff1" CausesValidation="False" CommandName="fname"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <td width="15%" valign="top" align="left">
                                            <asp:LinkButton ID="lbatmoff2" runat="server" Text='AtmOff2' CommandArgument="ibatmoff2"
                                                CommandName="atmoff2lname" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ibatmoff2" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                Visible="false" CommandArgument="ibatmoff2" CausesValidation="False" CommandName="atmoff2lname"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <td width="13%" valign="top" align="left">
                                            <asp:LinkButton ID="lbruntype" runat="server" Text='Run Type' CommandArgument="ImageButton2"
                                                CommandName="runtyperemarks" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ImageButton2" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                                Visible="false" CommandArgument="ImageButton2" CausesValidation="False" CommandName="runtyperemarks"
                                                OnClick="SortMe"></asp:ImageButton>
                                        </td>
                                        <%-- <td width="10%"  visible="false" valign="top">
                                    <asp:LinkButton ID="lbvehicle" runat="server" Text='Vehicle' CommandArgument="ibvehicle"
                                        CommandName="vehicleno" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibvehicle" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="false" CommandArgument="ibvehicle" CausesValidation="False" CommandName="vehicleno"
                                        OnClick="SortMe"></asp:ImageButton>
                                </td>--%>
                                        <td width="3%" valign="top" align="left" visible="false">
                                            <asp:LinkButton ID="lbrt" runat="server" Visible="false" Text='RT' CommandArgument="ibrt"
                                                CommandName="runtype" OnClick="SortMe"></asp:LinkButton>
                                            <asp:ImageButton ID="ibrt" runat="server" AlternateText="Sort" Visible="false" ImageUrl="../../images/up.gif"
                                                CommandArgument="ibrt" CausesValidation="False" CommandName="runtype" OnClick="SortMe">
                                            </asp:ImageButton>
                                        </td>
                                    </tr>
                                </table>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                    <tr>
                                        <td valign="top" align="left" width="15%">
                                            <asp:HyperLink ID="hledit" runat="server" ImageUrl="../../images/icon-pencil.gif"
                                                ToolTip="Edit Daily Run" AccessKey="e" Visible="False"></asp:HyperLink>
                                            <asp:HyperLink ID="hleplus" AccessKey="e" runat="server" ImageUrl="../../images/plus.gif"
                                                Visible='<%# Session("IsAddAtmAllowed")%>'></asp:HyperLink>
                                            <asp:HyperLink runat="server" ImageUrl="../../images/plus.gif" ID="hlplusstop" ToolTip="Add More Stop to Daily Run" Visible='<%# Session("IsAddStopAllowed")%>'>Add More Stops to Daily Run</asp:HyperLink>
                                            <asp:HyperLink runat="server" ImageUrl="../../images/plus.gif" ID="hlplusadhocstop" ToolTip="Add More Adhoc Stop to Daily Run" Visible='<%# Session("IsAddStopAllowed")%>'>Add More Adhoc Stops to Daily Run</asp:HyperLink>
                                             <asp:HyperLink runat="server" ImageUrl="../../images/plus.gif"  ID="hlplusorder" ToolTip="Add More BGS Job to Daily Run" Visible='<%# Session("IsAddStopAllowed")%>'>Add More Orders to Daily Run</asp:HyperLink>
						  <%--For adding additional cases in BGVS--%>
                                              <asp:HyperLink runat="server" ImageUrl="../../images/plus.gif" ID="hlpluscase" Visible="false">Add More Case to Daily Run</asp:HyperLink>
                                             <%-------------------------End----------------------------------%>
                                            <asp:ImageButton runat="server" Visible='<%# Session("IsDeleteAllowed")%>' EnableViewState="False"
                                             ImageUrl="../../images/icon-delete.gif" AlternateText="Delete" CommandName="Delete"
                                             CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                            <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../images/icon-floppy.gif"
                                                AlternateText="Save1" CommandName="Save1" CausesValidation="False" ID="cmdsave"
                                                Visible="false"></asp:ImageButton>
                                            <asp:Label ID="lblcomp" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.isfinalised")%>'></asp:Label>
                                            <asp:ImageButton runat="server" ID="cmdcompleted" CommandName="completed" AlternateText="completed"
                                                ImageUrl="../../Images/approve2.gif"></asp:ImageButton>
                                            <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/user.GIF"
                                                AlternateText="Assign Atmofficer" CommandName="AtmO" CausesValidation="False"
                                                ID="imbassignAtmO"></asp:ImageButton>
                                        </td>
                                        <td width="13%" valign="top">
                                            <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.branchid")%>'
                                                ID="lblbranchid"></asp:Label>
                                            <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.rundate")%>'
                                                ID="lblrundate"></asp:Label>
                                            <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.shiftid")%>'
                                                ID="lblshiftid"></asp:Label>
                                            <asp:Label ID="lblbranch" CssClass="normalTextSmaller" runat="server" Visible="true"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="5%" align="left">
                                            <asp:LinkButton Visible="True" ID="lbrun" CssClass="normalTextSmaller" runat="server"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>' CommandName='select'></asp:LinkButton>
                                            <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>'></asp:Label>
                                            <asp:Label ID="lblruntypeid" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runtypeid")%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="9%" align="center">
                                            <asp:TextBox ID="txtrouteamt" Visible="False" Width="100%" MaxLength="9" CssClass="fr2"
                                                runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.runamt")%>'></asp:TextBox>
                                            <asp:Label ID="lblrouteamt" runat="server" CssClass="normalTextSmallerbOLD" Visible="True"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runamt")%>'></asp:Label>
                                        </td>
                                        <%-- Changes done on 10-11-2008 by Santosh-- (Start)--%>
                                        <td valign="top" width="8%" align="left">
                                            <asp:Label ID="lbrundate" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                Text='<%#ConvertFormatDate(DataBinder.Eval(Container,"DataItem.rundate"))%>'></asp:Label>
                                        </td>
                                        <%-- Changes done on 10-11-2008 by Santosh-- (End)--%>
                                        <td valign="top" width="5%" align="left">
                                            <asp:Label ID="lblst" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                Text='<%#ConvertFormatTime(DataBinder.Eval(Container,"DataItem.starttime"))%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="5%" align="left">
                                            <asp:Label ID="lblend" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                Text='<%#ConvertFormatTime(DataBinder.Eval(Container,"DataItem.endtime"))%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="15%" align="left">
                                            <asp:DropDownList ID="ddloff1" CssClass="fr2" Visible="false" Width="130" runat="server"
                                                DataTextField="fname" DataValueField="employeeid" Font-Size="7.5pt">
                                            </asp:DropDownList>
                                            <asp:HiddenField ID="hdnatmo1id" runat="server" Value='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid")%>' />
                                            <asp:Label runat="server" ID="lblatmoff1" Visible="false" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid")%>'></asp:Label>
                                            <asp:Label runat="server" ID="lblatmf1" Visible="false" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.fname") %>'></asp:Label>
                                            <asp:Label runat="server" ID="lblatmo1" Visible="true" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.fname") %>'></asp:Label>
                                            <asp:Label runat="server" ID="lblatmo1id" Visible="false" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid") %>'></asp:Label>
                                        </td>
                                        <td valign="top" width="15%" align="left">
                                            <asp:DropDownList ID="ddloff2" CssClass="fr2" Visible="false" Width="130" runat="server"
                                                DataTextField="fname" DataValueField="employeeid" Font-Size="7.5pt">
                                            </asp:DropDownList>
                                            <asp:HiddenField ID="hdnatmo2id" runat="server" Value='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid")%>' />
                                            <asp:Label runat="server" ID="lblatmoff2" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid")%>'></asp:Label>
                                            <asp:Label runat="server" ID="lblatm2" Visible="false" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2fname") %>'></asp:Label>
                                            <asp:Label runat="server" ID="lblatmo2" Visible="true" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2fname") %>'></asp:Label>
                                            <asp:Label runat="server" ID="lblatmo2id" Visible="false" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid") %>'></asp:Label>
                                         <asp:Label runat="server" ID="lblisdcv" Visible="false" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.IsDCVRoute") %>'></asp:Label>
                                        </td>
                                        <td valign="top" width="13%" align="left">
                                            <asp:Label runat="server" ID="lblruntype" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.runtyperemarks") %>'></asp:Label>
                                        </td>
                                        <td valign="top" width="3%" align="left" visible="false">
                                            <asp:Label runat="server" ID="Label1" Visible="false" CssClass="normalTextSmallerBold"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runtype")%>'></asp:Label>
                                            <asp:Label ID="lbliscomp" Visible="false" Text='<%# DataBinder.Eval(Container,"Dataitem.iscompleted")%>'
                                                CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                            <asp:HiddenField ID="Hdnishoilday" runat="server"  Value='<%#DataBinder.Eval(Container, "DataItem.ishoilday") %>'   />
                                             <asp:HiddenField ID="hdnisallowed" runat="server"  Value='<%#DataBinder.Eval(Container, "DataItem.isallowed")%>'   />

                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                            <SelectedItemTemplate>
                                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                    <tr>
                                        <td valign="top" align="left" width="15%">
                                            <asp:HyperLink ID="shlatm" AccessKey="e" runat="server" ImageUrl="../../images/plus.gif"
                                                Visible='<%# Session("IsAddAtmAllowed")%>'></asp:HyperLink>
                                            <asp:HyperLink runat="server" ImageUrl="../../images/plus.gif" ID="shlstop" Visible='<%# Session("IsAddStopAllowed")%>'>Add More Stops to Daily Run</asp:HyperLink>
                                            <asp:HyperLink runat="server" ImageUrl="../../images/plus.gif" ID="shlAdhocStop" Visible='<%# Session("IsAddStopAllowed")%>'>Add More Adhoc Stops to Daily Run</asp:HyperLink>
                                            <asp:HyperLink runat="server" ImageUrl="../../images/plus.gif" ID="shlorder" Visible='<%# Session("IsAddStopAllowed")%>'>Add More Orders to Daily Run</asp:HyperLink>
                                            
                                            <asp:ImageButton runat="server" Visible='<%# Session("IsDeleteAllowed")%>' EnableViewState="False"
                                                ImageUrl="../../images/icon-delete.gif" AlternateText="Delete" CommandName="Delete"
                                                CausesValidation="False" ID="sibdelete"></asp:ImageButton>
                                            <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../images/icon-floppy.gif"
                                                AlternateText="Save" CommandName="Save" CausesValidation="False" ID="sibadd"
                                                Visible="false"></asp:ImageButton>
                                            <asp:Label ID="slblisfina" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.isfinalised")%>'></asp:Label>
                                            <asp:ImageButton runat="server" ID="sibcompleted" CommandName="completed" AlternateText="completed"
                                                ImageUrl="../../Images/approve2.gif"></asp:ImageButton>
                                            <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/user.GIF"
                                                AlternateText="Assign Atmofficer" CommandName="AtmO" CausesValidation="False"
                                                ID="imbassignAtmOS"></asp:ImageButton>
                                        </td>
                                        <td width="13%" valign="top">
                                            <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.branchid")%>'
                                                ID="slblbranchid"></asp:Label>
                                            <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.rundate")%>'
                                                ID="slblrundate"></asp:Label>
                                            <asp:Label runat="server" Visible="False" Text='<%#DataBinder.Eval(container,"DataItem.shiftid")%>'
                                                ID="slblshiftid"></asp:Label>
                                            <asp:Label ID="slblbranchname" CssClass="normalTextSmaller" runat="server" Visible="true"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="5%" align="left">
                                            <asp:LinkButton Visible="True" ID="slbruno" CssClass="normalTextSmaller" runat="server"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>' CommandName='deselect'></asp:LinkButton>
                                            <asp:Label ID="slblruno" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runno")%>'></asp:Label>
                                            <asp:Label ID="slblruntypeid" CssClass="normalTextSmaller" runat="server" Visible="False"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runtypeid")%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="9%" align="center">
                                            <asp:TextBox ID="stxtrunamt" Visible="False" Width="100%" MaxLength="9" CssClass="fr2"
                                                runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.runamt")%>'></asp:TextBox>
                                            <asp:Label ID="slblrunamt" runat="server" CssClass="normalTextSmallerbOLD" Visible="True"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runamt")%>'></asp:Label>
                                        </td>
                                        <%-- Changes done on 10-11-2008 by Santosh-- (Start)--%>
                                        <td valign="top" width="8%" align="left">
                                            <asp:Label ID="slbrundate" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                Text='<%#ConvertFormatDate(DataBinder.Eval(Container,"DataItem.endtime"))%>'></asp:Label>
                                        </td>
                                        <%-- Changes done on 10-11-2008 by Santosh-- (End)--%>
                                        <td valign="top" width="5%" align="left">
                                            <asp:Label ID="slblst" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                Text='<%#ConvertFormatTime(DataBinder.Eval(Container,"DataItem.starttime"))%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="5%" align="left">
                                            <asp:Label ID="slblstoptime" runat="server" CssClass="normalTextSmaller" Visible="True"
                                                Text='<%#ConvertFormatTime(DataBinder.Eval(Container,"DataItem.endtime"))%>'></asp:Label>
                                        </td>
                                        <td valign="top" width="15%" align="left">
                                            <asp:DropDownList ID="sddlempid" Visible="false" CssClass="fr2" Width="130" runat="server"
                                                DataTextField="fname" DataValueField="employeeid" Font-Size="7.5pt">
                                            </asp:DropDownList>
                                            <asp:HiddenField ID="hdnSatmo1id" runat="server" Value='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid")%>' />
                                            <asp:Label runat="server" ID="slblatmoff1" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid")%>'></asp:Label>
                                            <asp:Label runat="server" ID="slblatm1" Visible="true" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.fname") %>'></asp:Label>
                                            <asp:Label runat="server" ID="slbatm1id" Visible="false" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer1empid") %>'></asp:Label>
                                        </td>
                                        <td valign="top" width="15%" align="left">
                                            <asp:DropDownList ID="sddlempid2" Visible="false" CssClass="fr2" Width="130" runat="server"
                                                DataTextField="fname" DataValueField="employeeid" Font-Size="7.5pt">
                                            </asp:DropDownList>
                                            <asp:HiddenField ID="hdnSatmo2id" runat="server" Value='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid")%>' />
                                            <asp:Label runat="server" ID="slblatmoff2" Visible="False" Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid")%>'></asp:Label>
                                            <asp:Label runat="server" ID="slblatm2" Visible="true" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.atmoff2fname") %>'></asp:Label>
                                            <asp:Label runat="server" ID="slbatm2id" Visible="false" Width="125" CssClass="normalTextSmaller"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.atmofficer2empid") %>'></asp:Label>
                                                <asp:Label runat="server" ID="slblisdcv" Visible="false" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.IsDCVRoute") %>'></asp:Label>
                                        </td>
                                        <td valign="top" width="13%" align="left">
                                            <asp:Label runat="server" ID="lblruntype" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.runtyperemarks") %>'></asp:Label>
                                        </td>
                                        <td valign="top" width="3%" align="left">
                                            <asp:Label runat="server" ID="Label13" Visible="False" CssClass="normalTextSmallerBold"
                                                Text='<%#DataBinder.Eval(Container,"DataItem.runtype")%>'></asp:Label>
                                            <asp:Label ID="slbliscompleted" Text='<%# DataBinder.Eval(Container,"Dataitem.iscompleted")%>'
                                                Visible="False" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                <asp:HiddenField ID="Hdnishoilday" runat="server"  Value='<%#DataBinder.Eval(Container, "DataItem.ishoilday") %>'   />
                                                 <asp:HiddenField ID="hdnisallowed" runat="server"  Value='<%#DataBinder.Eval(Container, "DataItem.isallowed")%>'   />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" width="90%" colspan="9">
                                            <table cellspacing="2" cellpadding="1" width="100%" bgcolor="#ffffff" border="0">
                                                <tr>
                                                    <td width="10%">
                                                        &nbsp;
                                                    </td>
                                                    <td valign="top" width="90%">
                                                        <asp:DataList ID="dlbc1" runat="server" BorderColor="#ffffff" DataKeyField="dailyrunatmid"
                                                            CellSpacing="0" OnItemCommand="dlbc1_ItemCommand" OnItemDataBound="dlbc1_ItemDataBound"
                                                            DataSource='<%# bindDrAtm(DataBinder.Eval(Container.DataItem, "dailyrunid")) %>'
                                                            CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                            HeaderStyle-ForeColor="#ffffff" EnableViewState="True" GridLines="Both">
                                                            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                            <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                            <HeaderTemplate>
                                                                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                                    <tr>
                                                                        <td valign="top" align="center" width="9%">
                                                                            <asp:Label ID="lbbranchid" CssClass="normalTextSmaller" Visible="false" runat="server"
                                                                                Text='<%# DataBinder.Eval(Container.Dataitem,"branchid")%>' />
                                                                            <asp:ImageButton ID="ibaddmultiple" runat="server" ImageUrl="../../Images/copy.GIF"
                                                                                ToolTip="Add Multiple Amount" />
                                                                            <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/action_forward.gif"
                                                                                AlternateText="Atm/Stop Transfer" CommandName="Transfer" CausesValidation="False"
                                                                                ID="imbtransfer" Visible='<%# Session("IsAtmTransfer") %>'></asp:ImageButton>
                                                                            <asp:Label ID="lbldailyrunid" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"dailyrunid") %>'></asp:Label>
                                                                        </td>
                                                                        <td valign="top" width="20%">
                                                                            Customer
                                                                        </td>
                                                                        <td valign="top" width="12%">
                                                                            Atm/Stop id
                                                                        </td>
                                                                        <td valign="top" width="15%">
                                                                            Amt
                                                                        </td>
                                                                        <td valign="top" width="10%">
                                                                            Landmark
                                                                        </td>
                                                                        <td valign="top" width="15%">
                                                                            Arrival Time
                                                                        </td>
                                                                        <td valign="top" width="8%">
                                                                            Upper L
                                                                        </td>
                                                                        <td valign="top" width="8%">
                                                                            Lower L
                                                                        </td>
                                                                        <%-- <td valign="top" width="8%">
                                                                            Stop Name
                                                                        </td>
                                                                         <td valign="top" width="8%">
                                                                            Stop Type
                                                                        </td>--%>
                                                                    </tr>
                                                                </table>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <table cellspacing="2" id="child" runat="server" cellpadding="1" border="0" width="100%">
                                                                    <tr>
                                                                        <td align="center" width="9%">
                                                                            <asp:Label ID="lblstopid" runat="server" Visible="False" Text='' />
                                                                            <%--<asp:Label ID="lblATmN" runat="server" Visible="False" Text='<%# DataBinder.Eval(Container.DataItem,"atmid")%>' />--%>
                                                                            <asp:ImageButton runat="server" ImageUrl="../../images/icon-delete.gif" AlternateText="Delete"
                                                                                CommandArgument='<%# DataBinder.Eval(Container.DataItem,"lowerlocktypeid")%>'
                                                                                CausesValidation="False" ID="cmddel2" CommandName='<%# DataBinder.Eval(Container.DataItem,"dailyrunatmid")%>'
                                                                                OnClick="dratmDelete" Visible='<%# Session("IsDeleteAllowed")%>'></asp:ImageButton>
                                                                            <asp:ImageButton runat="server" ImageUrl="../../images/icon-floppy.gif" AlternateText="Save"
                                                                                CommandArgument='<%# DataBinder.Eval(Container.DataItem,"lowerlocktypeid")%>'
                                                                                CommandName='<%# DataBinder.Eval(Container.DataItem,"dailyrunatmid")%>' CausesValidation="False"
                                                                                ID="cmdsave3" Visible='<%# Session("IsAddAllowed")%>'></asp:ImageButton>
                                                                            <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                                                            <asp:ImageButton runat="server" ImageUrl="~/Images/action_forward.gif" AlternateText="Atm/Stop Transfer"
                                                                                CommandName="Transfer" CausesValidation="False" EnableViewState="false" ID="imtransfer"
                                                                                Visible='<%# Session("IsAtmTransfer") %>'></asp:ImageButton>
                                                                        </td>
                                                                        <td valign="top" width="20%" align="Left">
                                                                            <asp:Label ID="lblcustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.customername")%>' />
                                                                        </td>
                                                                        <td valign="top" width="12%" align="Left">
                                                                            <asp:Label ID="lblatm" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.atmnumber")%>' />
                                                                            <asp:Label ID="lbldailyrunatmiddlbc1" CssClass="normalTextSmaller" Visible="false"
                                                                                runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.dailyrunatmid")%>' />
                                                                            <asp:Label ID="lblbranchidddlbc1" Visible="false" CssClass="normalTextSmaller" runat="server"
                                                                                Text='<%# DataBinder.Eval(Container,"Dataitem.branchid")%>' />
                                                                        </td>
                                                                        <td valign="top" width="15%" align="Left">
                                                                            <asp:TextBox ID="txtatmamt" Width="75%" CssClass="fr2" MaxLength="9" runat="server"
                                                                                Text='<%# DataBinder.Eval(Container,"Dataitem.atmamount")%>'></asp:TextBox>
                                                                        </td>
                                                                        <td valign="top" width="10%" align="Left">
                                                                            <asp:Label ID="lbldmark" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"Dataitem.landmarkname")%>' />
                                                                            <asp:Label ID="lbrundate" CssClass="normalTextSmaller" Visible="false" runat="server"
                                                                                Text='<%# DataBinder.Eval(Container,"Dataitem.rundate")%>' />
                                                                        </td>
                                                                        <td valign="top" width="15%" align="Left">
                                                                            <asp:Label ID="lbatime" CssClass="normalTextSmaller" runat="server" Text='<%# GetTime(DataBinder.Eval(Container,"Dataitem.arrivaltime"))%>' />
                                                                        </td>
                                                                        <td valign="top" width="8%" align="Left">
                                                                            <asp:Label ID="lbuploc" Text='<%# DataBinder.Eval(Container,"Dataitem.upperlocktypecode")%>'
                                                                                Enabled="True" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td valign="top" width="8%" align="Left" visible="false">
                                                                            <asp:Label ID="lblwloc" Text='<%# DataBinder.Eval(Container,"Dataitem.lowerlocktypecode")%>'
                                                                                Enabled="True" Visible="false" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                                            <asp:Label ID="lbliscompleted" Text='<%# DataBinder.Eval(Container,"Dataitem.iscompleted")%>'
                                                                                Visible="False" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td valign="top" align="Left">
                                                                            <asp:Label ID="lblStopname" Visible="false" Text='<%# DataBinder.Eval(Container,"Dataitem.billingstopname")%>'
                                                                                Enabled="True" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td valign="top" align="Left">
                                                                            <asp:Label ID="lblStoptype" Visible="false" Text='<%# DataBinder.Eval(Container,"Dataitem.stoptype")%>'
                                                                                Enabled="True" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                                        </td>
                                                                          <td valign="top" align="Left">
                                                                            <asp:Label ID="lblActivityid" Visible="false" Text='<%# DataBinder.Eval(Container,"Dataitem.activityid")%>'
                                                                                Enabled="True" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                                                          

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
                    <td colspan="2">
                        <table cellspacing="0" cellpadding="0" border="0" width="100%">
                            <tr>
                                <td width="10%" colspan="5">
                                    &nbsp;
                                </td>
                                <td width="60%">
                                    <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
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
                    <td colspan="2">
                        <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                            DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                            ShowSummary="True"></asp:ValidationSummary>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="center" colspan="2">
                        <!--#Include virtual="../../includes/hotkeylist.inc"-->
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <uc1:PopMessageControl ID="PopMessageControl1" PopUpId="InformationForm1" Title="Information"
        OnOkClicked="PopMessageControl1_OkClicked" runat="server">
        <Content>
            <asp:Label runat="server" ID="lblPopMessage"></asp:Label>
            <br />
        </Content>
    </uc1:PopMessageControl>
</asp:Content>
