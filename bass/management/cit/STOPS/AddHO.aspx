<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AddHO.aspx.vb" Inherits="BASS.AddHO" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link id="Link1" href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
    <title>Add Multiple Hand Over Stops</title>

    <script language="javascript" type="text/javascript">
        function GetCheckBoxCheckUnCheck(objddl,objchk)
        {   
            var objdropdown  = document.getElementById(objddl)
            var objcheckbox  = document.getElementById(objchk)
            var val = objdropdown.options[objdropdown.selectedIndex].value;
            if (parseInt(val) != 0)
            {   DisableErrorOnDDLchange('dgHOstop',objdropdown)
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
        
        
        function DGSelectOrUnselectAll(grdid,obj,objlist)
        {   
            //this function decides whether to check or uncheck all
            if(obj.checked) 
                DGSelectAll(grdid,objlist) 
            else 
                DGUnselectAll(grdid,objlist) 
        } 
        
        
        function DGSelectAll(grdid,objid)
        { 
        
            //.this function is to check all the items
            var chkbox; 
            var i=3; 

            chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid); 
            
            
            while(chkbox!=null)
            { 
            
                chkbox.checked=true; 
                i=i+1; 
                if (i <= 9 )
                {
                    chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid); 
                }else
                    {
                        chkbox=document.getElementById(grdid + '_ctl' + i + '_' + objid);
                    }
                
            } 

        }//-------------- 
        
        
        function DGUnselectAll(grdid,objid)
        { 
            //.this function is to uncheckcheck all the items
            var chkbox; 
            var i=3; 

            chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid); 

            while(chkbox!=null)
            { 
                chkbox.checked=false; 
                i=i+1; 
                chkbox=document.getElementById(grdid + '_ctl0' + i + '_' + objid); 
            } 
        }
        
        
        function ApplyAll()
        {
            var obj = document.getElementById("chkapplytoall")
            if(obj.checked)
            { 
                if(ApplyAllCheck()  == false)
                {
                    alert('Please select Hand Over Date & Hand Over Reason.');
                    return false;
                }
            
            }else 
                {
                    ApplyAllUnCheck(); 
                    return true;
                }
        }
                
                
           function ApplyAllCheck()
           {
                var objtxthodate1 = document.getElementById("txthodate1");
                var objddlreasonall = document.getElementById("ddlreasonall");
            
            
                if (parseInt(objddlreasonall.options[objddlreasonall.selectedIndex].value) == 0 || objtxthodate1.value == "" )
                {
                    return false;
                }else
                    {
                        var ddlreason;
                        var txthodate;
                        var chkbox; 
                        var i=3; 

                        chkbox=document.getElementById('dgHOstop_ctl0' + i + '_chk');
                        ddlreason = document.getElementById('dgHOstop_ctl0' + i + '_ddlreason');
                        txthodate = document.getElementById('dgHOstop_ctl0' + i + '_txthodate');
            
                        while(chkbox!=null)
                        {             
                            chkbox.checked=true;
                            if (i <= 9 )
                            {   
                                ddlreason=document.getElementById('dgHOstop_ctl0' + i + '_ddlreason' );
                                ddlreason.options[objddlreasonall.selectedIndex].selected = true;
                                txthodate=document.getElementById('dgHOstop_ctl0' + i + '_txthodate' );
                                txthodate.value = objtxthodate1.value
                            }else
                                {
                                    ddlreason=document.getElementById('dgHOstop_ctl' + i + '_ddlreason' );
                                    ddlreason.options[objddlreasonall.selectedIndex].selected = true;
                                    txthodate=document.getElementById('dgHOstop_ctl' + i + '_txthodate' );
                                    txthodate.value = objtxthodate1.value                            
                                }
                            i=i+1;
                            if (i <= 9 )
                            {   
                                chkbox=document.getElementById('dgHOstop_ctl0' + i + '_chk')                            
                            }else
                                {
                                    chkbox=document.getElementById('dgHOstop_ctl' + i + '_chk');
                                }
                                         
                         }
                    return true;
                    }
           }
            
            
            function ApplyAllUnCheck()
            {
                var objtxthodate1 = document.getElementById("txthodate1");
                var objddlreasonall = document.getElementById("ddlreasonall");
                var ddlreason;
                var txthodate;
                var chkbox; 
                var i=3; 

                chkbox=document.getElementById('dgHOstop_ctl0' + i + '_chk');
                ddlreason = document.getElementById('dgHOstop_ctl0' + i + '_ddlreason');
                txthodate = document.getElementById('dgHOstop_ctl0' + i + '_txthodate');
            
                while(chkbox!=null)
                {             
                  chkbox.checked=false;
                  if (i <= 9 )
                  {   
                    ddlreason=document.getElementById('dgHOstop_ctl0' + i + '_ddlreason' );
                    ddlreason.options[0].selected = true;
                    txthodate=document.getElementById('dgHOstop_ctl0' + i + '_txthodate' );
                    txthodate.value = "";
                   }else
                        {
                         ddlreason=document.getElementById('dgHOstop_ctl' + i + '_ddlreason' );
                         ddlreason.options[0].selected = true;
                         txthodate=document.getElementById('dgHOstop_ctl' + i + '_txthodate' );
                         txthodate.value = "";                            
                        }
                   i=i+1;
                   if (i <= 9 )
                   {   
                      chkbox=document.getElementById('dgHOstop_ctl0' + i + '_chk');                            
                   }else
                       {
                          chkbox=document.getElementById('dgHOstop_ctl' + i + '_chk');
                       }
                }              
            }
            
            
            function isValidDate(txthodate)
            {
                var obj = document.getElementById(txthodate)
                var dateExpression = /(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))/
                if (obj.value != '')          
                {
                    if (obj.value.search(dateExpression)==-1)
                    {
                        obj.focus();
                        alert("Please enter proper date Ex. DD/MM/YYYY.");
                        return false;
                    }else {return true;}
                }else{return true;}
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
        
        function DisableErrorHOdate(DgName,objTxtHOdate)
        {
            if (isValidDate(objTxtHOdate.id) == true)
            {
                var dv ;
                dv=document.getElementById('dv');
                var chk = objTxtHOdate.id.split("_")
                var lblerror1 = DgName + '_' + chk[1] + '_lblerror1'                
                var objlblerror1 = document.getElementById(lblerror1)                
                objlblerror1.innerText=''                
                dv.style.visibility='hidden';             
            }
        }
        
        
        function DisableErrorOnCheckbox(DgName,objChk)
        {
            
            if (objChk.checked == false)
            {
                var dv ;
                dv=document.getElementById('dv');
                var chk = objChk.id.split("_")
                var lblerror = DgName + '_' + chk[1] + '_lblerror'
                var lblerror1 = DgName + '_' + chk[1] + '_lblerror1'
                var objlblerror = document.getElementById(lblerror)
                var objlblerror1 = document.getElementById(lblerror1)                
                objlblerror.innerText=''
                objlblerror1.innerText=''
                dv.style.visibility='hidden';  
            }                
        }
        
        
        function Validation(DgName,gridID,CheckBoxName,Message)
        {           
            if (SelectAllValidation(DgName,Message) == true)
            {
                if (ReasonValidation(DgName,gridID,CheckBoxName) == true)
                {
                    
                }
                else{return false;}
            }else{return false;}
            
             
        }
        
        
        
        
        
        function ReasonValidation(DgName,gridID,CheckBoxName)
        {
        
                var RetFlag = true;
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
                    if(Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl,0) >= 0 && Inputs[n].checked && Inputs[n].id != 'dgHOstop_ctl02_chkall')
                    {   
                        var ctlid;
                        var ddlreason;
                        var txthodate;
                        var lblerror;
                        var lblerror1;                        
                        ctlid = Inputs[n].id.split("_")
                        ddlreason = document.getElementById(DgName + '_' + ctlid[1] + '_ddlreason')
                        txthodate = document.getElementById(DgName + '_' + ctlid[1] + '_txthodate')
                        lblerror = document.getElementById(DgName + '_' + ctlid[1] + '_lblerror')
                        lblerror1 = document.getElementById(DgName + '_' + ctlid[1] + '_lblerror1')
                        
                        
                        if (txthodate.value == '')
                        {
                            lblerror1.innerText='*';
                            dv.style.visibility='visible';                            
                            alert('Please enter hand over date.');
                            RetFlag = false;
                            break;
                        }
                        else if (ddlreason.options[ddlreason.selectedIndex].value == 0 )
                        { 
                            lblerror.innerText='*';
                            dv.style.visibility='visible';
                            alert('Please select hand over reason.');                            
                            RetFlag = false;
                            break;
                        }else{RetFlag = true;}
                        
                        
                                                
                    }                
                }
                
                if (RetFlag == false)
                {   
                    return false;
                }
                else
                {
                    return true;
                }            
        }
              
        
        
    </script>

</head>
<body bottommargin="0" rightmargin="0" topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
        <table width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td colspan="0" bgcolor="#0066cc" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">
                    
                    </td>
                    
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
                <td align="left">
                    <table cellpadding="0" cellspacing="1" border="0">
                        <tr>
                            <td class="normalTextSmallerBold">
                                Hand Over Date :&nbsp;
                            </td>
                            <td>
                                <asp:TextBox ID="txthodate1" runat="server"></asp:TextBox>&nbsp;&nbsp;
                                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter proper hand over date Ex. DD/MM/YYYY"
                                    ControlToValidate="txthodate1" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                            <td class="normalTextSmallerBold">
                                Reason :&nbsp;
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlreasonall" runat="server" DataTextField="rejectedreason"
                                    DataValueField="rejectedreasonid">
                                </asp:DropDownList>&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:CheckBox ID="chkapplytoall" AutoPostBack="false" CssClass="normaltextsmallerBold"
                                    runat="server" Text="Apply To All " />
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
                    <asp:DataGrid ID="dgHOstop" runat="server" Width="100%" DataKeyField="stopid" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderWidth="0 px"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" AllowSorting="True"
                        BorderColor="#ffffff" AllowPaging="True">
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
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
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
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="9%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="9%" VerticalAlign="Top" CssClass="grid-first-item">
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
                                <HeaderStyle HorizontalAlign="left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="12%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblhodate" runat="server" Text="HO Date"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:TextBox runat="server" Width="75" ID="txthodate" CssClass="fr4"></asp:TextBox>
                                    <%--<asp:RequiredFieldValidator ID="rfv" Visible="true" runat="server" ControlToValidate="txthodate"
                                        CssClass="normalTextSmallerBold" EnableClientScript="false" Display="Dynamic">*</asp:RequiredFieldValidator>--%>
                                        <asp:Label ID="lblerror1" CssClass="normalTextSmallerBold" ForeColor="red" runat="server"
                                        Visible="true"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblreason" runat="server" Text="Reason"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlreason" Width="140" runat="server" DataTextField="rejectedreason"
                                        DataValueField="rejectedreasonid">
                                    </asp:DropDownList>
                                    <%--<asp:RangeValidator ID="rvreason" Visible="true" EnableClientScript="false" CssClass="normalTextSmallerBold"
                                        ControlToValidate="ddlreason" MinimumValue="1" MaximumValue="99999" runat="server"
                                        Type="Integer" Display="Dynamic">*</asp:RangeValidator>--%>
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
                <td colspan="2" width="100%" class="normalTextSmaller">                    
                        <%--<asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                        DisplayMode="BulletList"></asp:ValidationSummary>--%>
                        <div id="dv" style="visibility: hidden;">
                            <font size="2" color="red">We have found following Errors</font><br />
                            <br />
                            <font size="2" color="red">* Please select reject reason.</font><br />
                            <font size="2" color="red">* Please enter hand over date.</font>
                        </div>                    
                </td>
            </tr>
            <tr>
                <td valign="top" width="100%" colspan="0">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td width="35%" align="right">
                                <input type="submit" runat="server" id="btnsubmit" value="Submit" />
                            </td>
                            <td width="5%">
                                <input type="submit" runat="server" id="btnSubmitexit" value="Submit & Exit" />
                            </td>
                            <td width="10%" align="left">
                                <asp:Button ID="btncancel" runat="server" Text="Cancel" OnClientClick="javascript:window.close();" />
                            </td>
                            <td width="10%">
                                <input type="submit" runat="server" id="btnapprove" value="Submit & Approve" />
                            </td>
                            <td width="40%">
                                <input type="submit" runat="server" id="btnapproveexit" value="Approve & Exit" />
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
