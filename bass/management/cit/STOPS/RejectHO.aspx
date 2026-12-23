<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RejectHO.aspx.vb" Inherits="BASS.RejectHO" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link id="Link1" href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <title>Reject Multiple Hand Over Stops</title>

    <script language="javascript" type="text/javascript">
    
        function GetCheckBoxCheckUnCheck(objddl,objchk)        
        {   
            var objdropdown  = document.getElementById(objddl)
            var objcheckbox  = document.getElementById(objchk)
            var val = objdropdown.options[objdropdown.selectedIndex].value;
                
            if (parseInt(val) != 0)
            {   
                DisableErrorOnDDLchange('dgrejectstop',objdropdown)
                objcheckbox.checked = true;
            } else
                {
                    objcheckbox.checked = false;                       
                } 
        }
        
        
                
        
        
        
        
        
        function SelectAll(CheckBoxControl,DGName) 
        {
            if (CheckBoxControl.checked == true) 
            {
                var i;
                for (i=0; i < document.forms[0].elements.length; i++) 
                {
                    if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) 
                    {
                        document.forms[0].elements[i].checked = true;
                    }
                }
            } 
            else 
            {
                var i;
                for (i=0; i < document.forms[0].elements.length; i++) 
                {
                    if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1)) 
                    {
                        document.forms[0].elements[i].checked = false;
                    }
                }
            }
        }
        
        
        function SelectDDL(grdid,objid)
        {
            
            
            var ddlreason = document.getElementById("ddlreasonall")
            var ddlval = ddlreason.options[ddlreason.selectedIndex].value
            
            
            if(parseInt(ddlval) == 0)
            { 
                DGUnSelectAll(grdid,objid)            
            }else 
                {                    
                    DGSelectAll(grdid,objid)
                }
        }
        
        
        function DGSelectAll(grdid,objid)
        { 
        
            var ddl; 
            var ddlreason;
            var chkbox; 
            var i=3; 
                       
            chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid); 
            ddl = document.getElementById(grdid + '_ctl0' + i + '_ddlreason' ); 
            ddlreason=document.getElementById('ddlreasonall'); 
            var indx = ddlreason.selectedIndex;            
            
            while(chkbox!=null)
            { 
                chkbox.checked=true;
                if (i <= 9 )
                {
                    ddl=document.getElementById(grdid + '_ctl0' + i + '_ddlreason' );
                    ddl.options[indx].selected = true;
                    chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid);                                      
                }
                else
                    {
                        ddl=document.getElementById(grdid + '_ctl' + i + '_ddlreason' );
                        ddl.options[indx].selected = true;
                        chkbox=document.getElementById(grdid + '_ctl' + i + '_' + objid);
                    }
                    
                i=i+1;
                
                if (i <= 9 )
                {   
                    chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid) 
                                                                 
                }else
                  {
                    chkbox=document.getElementById(grdid + '_ctl' + i + '_' + objid);
                  }
            }   
                      
        }
        
        
        function DGUnSelectAll(grdid,objid)
        { 
        
            //.this function is to check all the items
            var ddl; 
            var ddlreason;
            var chkbox; 
            var i=3; 

            chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid); 
            ddl = document.getElementById(grdid + '_ctl0' + i + '_ddlreason' ); 
            ddlreason=document.getElementById('ddlreasonall'); 
            var indx = ddlreason.selectedIndex;            
            
            while(chkbox!=null)
            { 
                chkbox.checked=false;
                if (i <= 9 )
                {
                    ddl=document.getElementById(grdid + '_ctl0' + i + '_ddlreason' );
                    ddl.options[0].selected = true;
                    chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid);
                }
                else
                    {
                        ddl=document.getElementById(grdid + '_ctl' + i + '_ddlreason' );
                        ddl.options[0].selected = true;
                        chkbox=document.getElementById(grdid + '_ctl' + i + '_' + objid);
                    }
                i=i+1;
                if (i <= 9 )
                {   
                    chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid)                            
                }else
                  {
                    chkbox=document.getElementById(grdid + '_ctl' + i + '_' + objid);
                  }
            }            
        }
function SelectAllValidation(DGName,ObjMessage1)
        {            
	        var chkcheck = false;
	        var i;
	        for (i=0; i < document.forms[0].elements.length; i++)
	        {
	            if ((document.forms[0].elements[i].type == 'checkbox') && (document.forms[0].elements[i].name.indexOf(DGName) > -1))
        	    {
		            if (document.forms[0].elements[i].checked)
		            {
					    chkcheck = true;		
				    }
	            }
	        }
    	    
	        if (!chkcheck)
	        {
			    alert(ObjMessage1)
			    return false;
		    }else{return true;}	    		        
		}
		
		
		
		function DisableErrorOnDDLchange(DgName,objDDL)
        {
            
            
                var dv ;
                dv=document.getElementById('dv');
                var chk = objDDL.id.split("_")
                var lblerror = DgName + '_' + chk[1] + '_lblerror'
                var objlblerror = document.getElementById(lblerror)
                objlblerror.innerText=''
                dv.style.visibility='hidden';  
            
        }
        
        function DisableErrorOnCheckbox(DgName,objChk)
        {
            
            if (objChk.checked == false)
            {
                var dv ;
                dv=document.getElementById('dv');
                var chk = objChk.id.split("_")
                var lblerror = DgName + '_' + chk[1] + '_lblerror'
                var objlblerror = document.getElementById(lblerror)
                objlblerror.innerText=''
                dv.style.visibility='hidden';  
            }                
        }
        
        
        function Validation(DgName,gridID,CheckBoxName,Message)
        {
            
            if (SelectAllValidation(DgName,Message) == true)
            {
                var RetFlag;
                var TargetChildControl = CheckBoxName;
                var Inputs ;
                var Selects ;
                var Spans ;
                var dv ;
                dv=document.getElementById('dv');
                Inputs = gridID.getElementsByTagName("input");
                Selects = gridID.getElementsByTagName("select");
                Spans = gridID.getElementsByTagName("span");
                
                for(var n = 0; n < Inputs.length; ++n)
                {
                    if(Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl,0) >= 0 && Inputs[n].checked && Inputs[n].id != 'dgrejectstop_ctl02_chkall')
                    {   
                        var indx = Selects[n - 1].selectedIndex;
                        if (Selects[n - 1].options[indx].value == 0 )
                        {
                        
                            
                            var lblerror;
                            
                            if (n>=8)                            
                            {
                                lblerror=document.getElementById(DgName + '_ctl' + (n+2) + '_lblerror' )    
                                
                            }
                            else
                            {
                                lblerror=document.getElementById(DgName + '_ctl0' + (n+2) + '_lblerror' )
                                //alert(DgName + '_ctl0' + (n*7) + '_lblerror' + ' ' + 'hi')
                            }
                           
                            lblerror.innerText='*';
                            dv.style.visibility='visible';                            
                            RetFlag = 'False'
                            break;
                        }
                        else
                        {
                            RetFlag = 'True'                        
                        }                                                         
                    }                
                }
                if (RetFlag == 'False')
                {
                    
                    alert('Please select reason.');
                    return false;
                }
                else
                {
                    return true;
                }
             }
             else{return false;}            
        }        
        
    </script>

</head>
<body bottommargin="0" rightmargin="0" topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
        <table width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td colspan="0" bgcolor="#0066cc" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0">
                    <asp:Label runat="server" ID="lbltitle"></asp:Label>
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
                            <td valign="top" width="25%">
                                <asp:DropDownList ID="ddlbillingcust" DataTextField="billtocustomer" DataValueField="billtocustomerid"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>&nbsp;
                            </td>
                            <td valign="top" width="25%">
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
            <tr height="1">
                <td>
                </td>
            </tr>
            <tr>
                <td colspan="0" bgcolor="#000000" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
            </tr>
            <tr>
                <td>
                    <table cellpadding="0" cellspacing="1" border="0">
                        <tr>
                            <td class="normalTextSmallerBold">
                                Reason :&nbsp;
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlreasonall" runat="server" DataTextField="rejectedreason"
                                    DataValueField="rejectedreasonid">
                                </asp:DropDownList>&nbsp;&nbsp;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="1" colspan="0" valign="top" bgcolor="#ffffff">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td height="1" colspan="0" bgcolor="#000000" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td align="left" height="300" valign="top" colspan="0" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dgrejectstop" runat="server" Width="100%" DataKeyField="stopid"
                        HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                        BorderWidth="0 px" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana"
                        AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="3%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkall" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="8%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbrachname" runat="server" Text='Branch' CommandArgument="ibbranchname"
                                        CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibbranchname" CausesValidation="False" CommandName="branchname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                        Visible="True" />
                                    <asp:Label ID="lblstopdetailid" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container, "DataItem.stopdetailid")%>'></asp:Label>
                                    <asp:Label ID="lblstatusid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'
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
                                        CommandName="stopname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibstopname" CausesValidation="False" CommandName="stopname"
                                        OnClick="sortme"></asp:ImageButton>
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
                                        CommandName="stopdesc" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibdesc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibdesc" CausesValidation="False" CommandName="stopdesc"
                                        OnClick="sortme"></asp:ImageButton>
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
                                        CommandName="locationname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibloc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibloc" CausesValidation="False" CommandName="locationname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="hdnloc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locationname")%>'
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
                                        CommandName="cityname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcityname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibcityname" CausesValidation="False" CommandName="cityname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cityname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="13%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="13%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbtakeoverdate" runat="server" Text='TakeOver Date' CommandArgument="ibtakeoverdate"
                                        CommandName="takeoverdate" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibtakeoverdate" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibtakeoverdate" CausesValidation="False" CommandName="takeoverdate"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbltakoverdate" CssClass="normalTextSmaller" runat="server" Text='<%# SetDate(DataBinder.Eval(Container, "DataItem.takeoverdate"))%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="17%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="17%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblreason" runat="server" Text="Reason"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlreason" Width="150" runat="server" DataTextField="rejectedreason"
                                        DataValueField="rejectedreasonid">
                                    </asp:DropDownList>
                                    <%--<asp:RangeValidator ID="rvreason" EnableClientScript="true" CssClass="normalTextSmallerBold"
                                        ControlToValidate="ddlreason" MinimumValue="1" MaximumValue="99999" runat="server"
                                        ErrorMessage="Please select reject reason." Type="Integer" Display="Dynamic">*</asp:RangeValidator>--%>
                                    <asp:Label ID="lblerror" CssClass="normalTextSmallerBold" ForeColor="red" runat="server"
                                        Visible="true"></asp:Label>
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
                <td valign="top" width="100%" colspan="0">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td width="50%" align="right">
                                <input type="submit" runat="server" accesskey="A" id="btnsubmit" value="Submit" />
                            </td>
                            <td width="5%">
                                <input type="submit" runat="server" accesskey="A" id="btnSubmitexit" value="Submit & Exit" />
                            </td>
                            <td width="45%" align="left">
                                <asp:Button ID="btncancel" runat="server" Text="Cancel" OnClientClick="javascript:window.close();" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3" class="normalTextSmallerBold" align="center">
                                &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblmessage" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" align="center">
                    <!--#Include virtual="../../../includes/hotkeylist.inc"-->
                </td>
            </tr>
            <tr height="100%">
                <td align="center">
                    <asp:Label ID="lblcr" Text="(c) Copyright Brinks Arya India Pvt. Ltd." Font-Names="arial"
                        Font-Size="Smaller" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
