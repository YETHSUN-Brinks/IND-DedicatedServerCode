<%@ Control Language="VB" AutoEventWireup="false" CodeFile="StopEntry.ascx.vb" Inherits="UserControls_StopEntry" %>

<style type="text/css">
    .style1
    {
        width: 7%;
    }
</style>

<script language="javascript">
<!--     
  function updateds(dsn,pcn,diff) {     
  var dsnv = document.getElementById(dsn);
  var pcnv = document.getElementById(pcn);
  var diffv = document.getElementById(diff);
  pcnv.value = parseInt(checkint(dsnv.value));
  diffv.value = parseInt(checkint(pcnv.value)) - parseInt(checkint(dsnv.value));
  return updateamt();
  }
  function updatepc(dsn,pcn,diff) {     
  var dsnv = document.getElementById(dsn);
  var pcnv = document.getElementById(pcn);
  var diffv = document.getElementById(diff);
  diffv.value = parseInt(checkint(pcnv.value)) - parseInt(checkint(dsnv.value));
  return updateamt();
  }
  function updateamt(){
       var dsn1000 = document.getElementById('<%=txtdsn1000.ClientID %>');
       var pcn1000 = document.getElementById('<%=txtpcn1000.ClientID %>');                   
       var dsn500 = document.getElementById('<%=txtdsn500.ClientID %>');
       var pcn500 = document.getElementById('<%=txtpcn500.ClientID %>');       
       var dsn100 = document.getElementById('<%=txtdsn100.ClientID %>');
       var pcn100 = document.getElementById('<%=txtpcn100.ClientID %>');       
       var dsn50 = document.getElementById('<%=txtdsn50.ClientID %>');
       var pcn50 = document.getElementById('<%=txtpcn50.ClientID %>');
       var dsn20 = document.getElementById('<%=txtdsn20.ClientID %>');
       var pcn20 = document.getElementById('<%=txtpcn20.ClientID %>');
       var dsn10 = document.getElementById('<%=txtdsn10.ClientID %>');
       var pcn10 = document.getElementById('<%=txtpcn10.ClientID %>');
       var dsn5 = document.getElementById('<%=txtdsn5.ClientID %>');
       var pcn5 = document.getElementById('<%=txtpcn5.ClientID %>');
       var dsn2 = document.getElementById('<%=txtdsn2.ClientID %>');
       var pcn2 = document.getElementById('<%=txtpcn2.ClientID %>');
       var dsn1 = document.getElementById('<%=txtdsn1.ClientID %>');
       var pcn1 = document.getElementById('<%=txtpcn1.ClientID %>');
       
       var lbldsn1000 = document.getElementById('<%=lbldsn1000.ClientID %>');
       var lbldsn500 = document.getElementById('<%=lbldsn500.ClientID %>');
       var lbldsn100 = document.getElementById('<%=lbldsn100.ClientID %>');
       var lbldsn50 = document.getElementById('<%=lbldsn50.ClientID %>');
       var lbldsn20 = document.getElementById('<%=lbldsn20.ClientID %>');
       var lbldsn10 = document.getElementById('<%=lbldsn10.ClientID %>');
       var lbldsn5 = document.getElementById('<%=lbldsn5.ClientID %>');
       var lbldsn2 = document.getElementById('<%=lbldsn2.ClientID %>');
       var lbldsn1 = document.getElementById('<%=lbldsn1.ClientID %>');
       
       lbldsn1000.innerText = checkint(dsn1000.value)*1000;
       lbldsn500.innerText = checkint(dsn500.value)*500;
       lbldsn100.innerText = checkint(dsn100.value)*100;
       lbldsn50.innerText = checkint(dsn50.value)*50;
       lbldsn20.innerText = checkint(dsn20.value)*20;
       lbldsn10.innerText = checkint(dsn10.value)*10;
       lbldsn5.innerText = checkint(dsn5.value)*5;
       lbldsn2.innerText = checkint(dsn2.value)*2;
       lbldsn1.innerText = checkint(dsn1.value)*1;
   
       var txtdsnote = document.getElementById('<%=txtdsnote.ClientID %>');
       var txtpcnote = document.getElementById('<%=txtpcnote.ClientID %>');
       var txtdiffnote = document.getElementById('<%=txtdiffnote.ClientID %>');
              
       txtdsnote.value = parseInt(checkint(dsn1000.value)) + parseInt(checkint(dsn500.value)) + parseInt(checkint(dsn100.value)) + parseInt(checkint(dsn50.value)) + parseInt(checkint(dsn20.value)) + parseInt(checkint(dsn10.value)) + parseInt(checkint(dsn5.value)) + parseInt(checkint(dsn2.value)) + parseInt(checkint(dsn1.value)) 
       txtpcnote.value = parseInt(checkint(pcn1000.value)) + parseInt(checkint(pcn500.value)) + parseInt(checkint(pcn100.value)) + parseInt(checkint(pcn50.value)) + parseInt(checkint(pcn20.value)) + parseInt(checkint(pcn10.value)) + parseInt(checkint(pcn5.value)) + parseInt(checkint(pcn2.value)) + parseInt(checkint(pcn1.value)) 
       txtdiffnote.value = txtpcnote.value - txtdsnote.value 
              
       var txtdsnoteamt = document.getElementById('<%=txtdsnoteamt.ClientID %>');
       var txtpsnoteamt = document.getElementById('<%=txtpcnoteamt.ClientID %>');
       var txtdiffnoteamt = document.getElementById('<%=txtdiffnoteamt.ClientID %>');
       
       txtdsnoteamt.value = checkint(dsn1000.value)*1000 + checkint(dsn500.value)*500 + checkint(dsn100.value)*100 + checkint(dsn50.value)*50 + checkint(dsn20.value)*20 + checkint(dsn10.value)*10 + checkint(dsn5.value)*5 + checkint(dsn2.value)*2 + checkint(dsn1.value)*1
       txtpsnoteamt.value = checkint(pcn1000.value)*1000 + checkint(pcn500.value)*500 + checkint(pcn100.value)*100 + checkint(pcn50.value)*50 + checkint(pcn20.value)*20 + checkint(pcn10.value)*10 + checkint(pcn5.value)*5 + checkint(pcn2.value)*2 + checkint(pcn1.value)*1 
       txtdiffnoteamt.value = txtpsnoteamt.value - txtdsnoteamt.value        
       
       var txtdstotalamt = document.getElementById('<%=txtdstotalamt.ClientID %>');
       var txtpctotalamt = document.getElementById('<%=txtpctotalamt.ClientID %>');
       var txtdifftotal = document.getElementById('<%=txtdifftotal.ClientID %>');
              
       txtdstotalamt.value =  txtdsnoteamt.value 
       txtpctotalamt.value = txtpsnoteamt.value
       txtdifftotal.value = txtdiffnoteamt.value            
           
       
        if(document.getElementById('<%=txtdsc5.ClientID %>')){	        
           var dsc5 = document.getElementById('<%=txtdsc5.ClientID %>');
           var pcc5 = document.getElementById('<%=txtpcc5.ClientID %>');
           var dsc2 = document.getElementById('<%=txtdsc2.ClientID %>');
           var pcc2 = document.getElementById('<%=txtpcc2.ClientID %>');
           var dsc1 = document.getElementById('<%=txtdsc1.ClientID %>');
           var pcc1 = document.getElementById('<%=txtpcc1.ClientID %>');
           var dsc50 = document.getElementById('<%=txtdsc50.ClientID %>');
           var pcc50 = document.getElementById('<%=txtpcc50.ClientID %>');      
           var dsc25 = document.getElementById('<%=txtdsc25.ClientID %>');
           var pcc25 = document.getElementById('<%=txtpcc25.ClientID %>');
           var dsc010 = document.getElementById('<%=txtdsc010.ClientID %>');
           var pcc010 = document.getElementById('<%=txtpcc010.ClientID %>');
           var dsc05 = document.getElementById('<%=txtdsc05.ClientID %>');
           var pcc05 = document.getElementById('<%=txtpcc05.ClientID %>');
           var dsc01 = document.getElementById('<%=txtdsc01.ClientID %>');
           var pcc01 = document.getElementById('<%=txtpcc01.ClientID %>');
           var dsc020 = document.getElementById('<%=txtdsc020.ClientID %>');
           var pcc020 = document.getElementById('<%=txtpcc020.ClientID %>');
           
           
           
           var lbldsc5 = document.getElementById('<%=lbldsc5.ClientID %>');
           var lbldsc2 = document.getElementById('<%=lbldsc2.ClientID %>');
           var lbldsc1 = document.getElementById('<%=lbldsc1.ClientID %>');
           var lbldsc50 = document.getElementById('<%=lbldsc50.ClientID %>');
           var lbldsc25 = document.getElementById('<%=lbldsc25.ClientID %>');
           var lbldsc020 = document.getElementById('<%=lbldsc020.ClientID %>');
           var lbldsc010 = document.getElementById('<%=lbldsc010.ClientID %>');
           var lbldsc05 = document.getElementById('<%=lbldsc05.ClientID %>');
           var lbldsc01 = document.getElementById('<%=lbldsc01.ClientID %>');
           
           lbldsc5.innerText = Math.round((parseFloat(checkint(dsc5.value)*5)) * Math.pow(10,2))/Math.pow(10,2);
           lbldsc2.innerText = Math.round((parseFloat(checkint(dsc2.value)*2)) * Math.pow(10,2))/Math.pow(10,2);
           lbldsc1.innerText = Math.round((parseFloat(checkint(dsc1.value)*1)) * Math.pow(10,2))/Math.pow(10,2); 
           lbldsc50.innerText = Math.round((parseFloat(checkint(dsc50.value)*0.50)) * Math.pow(10,2))/Math.pow(10,2); 
           lbldsc25.innerText = Math.round((parseFloat(checkint(dsc25.value)*0.25)) * Math.pow(10,2))/Math.pow(10,2);
           lbldsc020.innerText = Math.round((parseFloat(checkint(dsc020.value)*0.20)) * Math.pow(10,2))/Math.pow(10,2); 
           lbldsc010.innerText = Math.round((parseFloat(checkint(dsc010.value)*0.10)) * Math.pow(10,2))/Math.pow(10,2);
           lbldsc05.innerText = Math.round((parseFloat(checkint(dsc05.value)*0.05)) * Math.pow(10,2))/Math.pow(10,2);  
           lbldsc01.innerText = Math.round((parseFloat(checkint(dsc01.value)*0.01)) * Math.pow(10,2))/Math.pow(10,2); 
           
           var txtdscoins = document.getElementById('<%=txtdscoins.ClientID %>');
           var txtpccoins = document.getElementById('<%=txtpccoins.ClientID %>');
           var txtdiffcoins = document.getElementById('<%=txtdiffcoins.ClientID %>');
           
           txtdscoins.value = parseInt(checkint(dsc5.value)) + parseInt(checkint(dsc2.value)) + parseInt(checkint(dsc1.value)) + parseInt(checkint(dsc50.value)) + parseInt(checkint(dsc25.value)) + parseInt(checkint(dsc010.value)) + parseInt(checkint(dsc05.value)) + parseInt(checkint(dsc01.value)) + parseInt(checkint(dsc020.value))
           txtpccoins.value = parseInt(checkint(pcc5.value)) + parseInt(checkint(pcc2.value)) + parseInt(checkint(pcc1.value)) + parseInt(checkint(pcc50.value)) + parseInt(checkint(pcc25.value)) + parseInt(checkint(pcc010.value)) + parseInt(checkint(pcc05.value)) + parseInt(checkint(pcc01.value)) + parseInt(checkint(pcc020.value))
           txtdiffcoins.value = txtpccoins.value - txtdscoins.value
           
           var txtdscoinsamt = document.getElementById('<%=txtdscoinsamt.ClientID %>');
           var txtpccoinsamt = document.getElementById('<%=txtpccoinsamt.ClientID %>');
           var txtdiffcoinsamt = document.getElementById('<%=txtdiffcoinsamt.ClientID %>');
                      
           txtdscoinsamt.value = Math.round((parseFloat(checkint(dsc5.value)*5) + parseFloat(checkint(dsc2.value)*2) + parseFloat(checkint(dsc1.value)*1) + parseFloat(checkint(dsc50.value)*0.50) + parseFloat(checkint(dsc25.value)*0.25) + parseFloat(checkint(dsc010.value)*0.10) + parseFloat(checkint(dsc05.value)*0.05) + parseFloat(checkint(dsc01.value)*0.01) + parseFloat(checkint(dsc020.value)*0.20)) * Math.pow(10,2))/Math.pow(10,2); 
           txtpccoinsamt.value = Math.round((parseFloat(checkint(pcc5.value)*5) + parseFloat(checkint(pcc2.value)*2) + parseFloat(checkint(pcc1.value)*1) + parseFloat(checkint(pcc50.value)*0.50) + parseFloat(checkint(pcc25.value)*0.25) + parseFloat(checkint(pcc010.value)*0.10) + parseFloat(checkint(pcc05.value)*0.05) + parseFloat(checkint(pcc01.value)*0.01) + parseFloat(checkint(pcc020.value)*0.20)) * Math.pow(10,2))/Math.pow(10,2); 
           txtdiffcoinsamt.value = txtpccoinsamt.value - txtdscoinsamt.value 
           
           txtdstotalamt.value =  parseFloat(txtdscoinsamt.value) + parseFloat(txtdsnoteamt.value)
           txtpctotalamt.value = parseFloat(txtpccoinsamt.value) + parseFloat(txtpsnoteamt.value)
           txtdifftotal.value = parseFloat(txtdiffcoinsamt.value) + parseFloat(txtdiffnoteamt.value)
        }
  }
  
   function ctside(check){
    var checkval = check.checked;     
    var txt1 = document.getElementById('<%=divcoins.ClientID %>');  
    
        if(check.checked == false  )
       {    //alert(txt1);
             //alert("1");
            //frm.elements[0].visible = false;
           
            
           txt1.style.visibility="hidden";
           
            //txt1.options[txt1.visible]=false
           removeentry();          
        }
        else if (check.checked == true )
            {//alert("2");
            //frm.elements[0].visible = true;
            txt1.style.visibility="visible"
            //txt1.options[txt1.visible]=true
         
        }
  }
  
  
  function removeentry(){
           
           var dsc5 = document.getElementById('<%=txtdsc5.ClientID %>');
           var pcc5 = document.getElementById('<%=txtpcc5.ClientID %>');
           var diffc5 = document.getElementById('<%=txtdiffc5.ClientID %>');
           var dsc2 = document.getElementById('<%=txtdsc2.ClientID %>');
           var pcc2 = document.getElementById('<%=txtpcc2.ClientID %>');
           var diffc2 = document.getElementById('<%=txtdiffc2.ClientID %>');
           var dsc1 = document.getElementById('<%=txtdsc1.ClientID %>');
           var pcc1 = document.getElementById('<%=txtpcc1.ClientID %>');
           var diffc1 = document.getElementById('<%=txtdiffc1.ClientID %>');
           var dsc50 = document.getElementById('<%=txtdsc50.ClientID %>');
           var pcc50 = document.getElementById('<%=txtpcc50.ClientID %>');
           var diffc50 = document.getElementById('<%=txtdiffc50.ClientID %>');      
           var dsc25 = document.getElementById('<%=txtdsc25.ClientID %>');
           var pcc25 = document.getElementById('<%=txtpcc25.ClientID %>');
           var diffc25 = document.getElementById('<%=txtdiffc25.ClientID %>');
           
           var txtdscoins = document.getElementById('<%=txtdscoins.ClientID %>');
           var txtpccoins = document.getElementById('<%=txtpccoins.ClientID %>');
           var txtdiffcoins = document.getElementById('<%=txtdiffcoins.ClientID %>');
           
           var txtdscoinsamt = document.getElementById('<%=txtdscoinsamt.ClientID %>');
           var txtpccoinsamt = document.getElementById('<%=txtpccoinsamt.ClientID %>');
           var txtdiffcoinsamt = document.getElementById('<%=txtdiffcoinsamt.ClientID %>');
                      
           dsc5.value=0;
           pcc5.value=0;
           diffc5.value=0;
           dsc2.value=0;
           pcc2.value=0;
           diffc2.value=0;
           dsc1.value=0;
           pcc1.value=0;
           diffc1.value=0;
           dsc50.value=0;
           pcc50.value=0;
           diffc50.value=0;
           dsc25.value=0;
           pcc25.value=0;
           diffc25.value=0;
           
           txtdscoins.value = 0;
           txtpccoins.value = 0; 
           txtdiffcoins.value =0
           txtdscoinsamt.value = 0;
           txtpccoinsamt.value =0;          
           txtdiffcoinsamt.value =0;
            
            var txtdstotalamt = document.getElementById('<%=txtdstotalamt.ClientID %>');
            var txtpctotalamt = document.getElementById('<%=txtpctotalamt.ClientID %>');
            var txtdifftotal = document.getElementById('<%=txtdifftotal.ClientID %>');
            
            var txtdsnoteamt = document.getElementById('<%=txtdsnoteamt.ClientID %>');
            var txtpsnoteamt = document.getElementById('<%=txtpcnoteamt.ClientID %>');
            var txtdiffnoteamt = document.getElementById('<%=txtdiffnoteamt.ClientID %>');
     
            txtdstotalamt.value =  parseFloat(txtdsnoteamt.value)
            txtpctotalamt.value =  parseFloat(txtpsnoteamt.value)
            txtdifftotal.value =  parseFloat(txtdiffnoteamt.value)
            
  }
  
  function TestDate(at) {
  
	if (TestString(at)==false) {
		alert("Please Enter Proper Date")
		return false;
		}		
	
	}
	
	function TestString(S) {

		return /^(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))?$/.test(S.value)
		}
 
    function validateformnull()
    {
    var ddl=document.getElementById('<%=ddlstop.ClientID%>')
    var date =document.getElementById('<%=txtdate.ClientID %>')
    var ddlsel1 = ddl.options[ddl.selectedIndex].value;
 
    if(date.value=="")
    {
    alert("Please Enter Date");
    date.focus();
    return false;
    }
         if(TestDate(date)==false)
     {
     date.focus();
     return false;
     
     }  
       
        if(ddlsel1==0)
	{
		ddl.focus();
		alert("Please Select Stop");
		return false;
	}
     if(getdateValidationCDP ('<%=txtdate.ClientID %>','Pickup ')==false)
     {
     return false;
     } 
    var ddl = document.getElementById('bastopid_ddlstop');    
    var ddlbr = document.getElementById('bastopid_ddlbranchname');
    var ddlbillc = document.getElementById('bastopid_ddlbillcust');
    var ddlcust = document.getElementById('bastopid_ddlcitcustomer');
    
    
    var txtstpid = document.getElementById('<%=hdnnewstopid.ClientID %>');    
    var txtbrid = document.getElementById('<%=hdnnewbranchid.ClientID %>');
    var txtbcustid = document.getElementById('<%=hdnnewbillcustid.ClientID %>');
    var txtcid = document.getElementById('<%=hdnnewcustomerid.ClientID %>');
    
    txtstpid.value = ddl.value ;
    txtbrid.value = ddlbr.value ;
    txtbcustid.value = ddlbillc.value ;
    txtcid.value = ddlcust.value;
    
//     if (Page_ClientValidate()== true)
//              {
//               return true;
//              }
//               else
//              {
//               return false;
//              }    
    }
    
  function updatetoserver(){
   var ddl = document.getElementById('bastopid_ddlstop');    
    var ddlbr = document.getElementById('bastopid_ddlbranchname');
    var ddlbillc = document.getElementById('bastopid_ddlbillcust');
    var ddlcust = document.getElementById('bastopid_ddlcitcustomer');
    
    
    var txtstpid = document.getElementById('<%=hdnnewstopid.ClientID %>');    
    var txtbrid = document.getElementById('<%=hdnnewbranchid.ClientID %>');
    var txtbcustid = document.getElementById('<%=hdnnewbillcustid.ClientID %>');
    var txtcid = document.getElementById('<%=hdnnewcustomerid.ClientID %>');
    
    txtstpid.value = ddl.value ;
    txtbrid.value = ddlbr.value ;
    txtbcustid.value = ddlbillc.value ;
    txtcid.value = ddlcust.value;
  }
  function validateform()
  {
    
    var ddl = document.getElementById('bastopid_ddlstop');    
    var ddlbr = document.getElementById('bastopid_ddlbranchname');
    var ddlbillc = document.getElementById('bastopid_ddlbillcust');
    var ddlcust = document.getElementById('bastopid_ddlcitcustomer');
    
    
    var txtstpid = document.getElementById('<%=hdnnewstopid.ClientID %>');    
    var txtbrid = document.getElementById('<%=hdnnewbranchid.ClientID %>');
    var txtbcustid = document.getElementById('<%=hdnnewbillcustid.ClientID %>');
    var txtcid = document.getElementById('<%=hdnnewcustomerid.ClientID %>');
    
    txtstpid.value = ddl.value ;
    txtbrid.value = ddlbr.value ;
    txtbcustid.value = ddlbillc.value ;
    txtcid.value = ddlcust.value;
    
    var nval = checkint(txtstpid.value)           
    if (nval=='0'){
        alert("Please Select Stop");
        return false;
    }

        
     if(getdateValidationCDP ('<%=txtdate.ClientID %>','Pickup ')==false)
     {
     return false;
     }     
     var txtdsnote = document.getElementById('<%=txtdsnote.ClientID %>');
     var txtpcnote = document.getElementById('<%=txtpcnote.ClientID %>');
     
     var txtdscoins = document.getElementById('<%=txtdscoins.ClientID %>');
     var txtpccoins = document.getElementById('<%=txtpccoins.ClientID %>');
           

     
     if (txtdsnote.value == null  || txtdsnote.value == 0  || txtdsnote.value == '') 
        if (confirm("You Have not enter Deposite Slip Note Amount. Want to continue ?")==true)
                  {
                  }
                   else
                   {return false;}
     if (txtpcnote.value == null  || txtpcnote.value == 0  || txtpcnote.value == '') 
        if (confirm("You Have not enter Physical Count Note Amount. Want to continue ?")==true)
                  {
                  }
                   else
                   {return false;}
                   
       if(document.getElementById('<%=txtdsc5.ClientID %>')){
             if (txtdscoins.value == null  || txtdscoins.value == 0  || txtdscoins.value == '') 
                if (confirm("You Have not enter Deposite Slip Coins Amount. Want to continue ?")==true)
                          {
                          }
                           else
                           {return false;}
             if (txtpccoins.value == null  || txtpccoins.value == 0  || txtpccoins.value == '') 
                if (confirm("You Have not enter Physical Count Coins Amount. Want to continue ?")==true)
                          {
                          }
                           else
                           {return false;}
       
       
       }
     
        
   var txtdsamt = document.getElementById('<%=txtdstotalamt.ClientID %>');
   var txtpcamt = document.getElementById('<%=txtpctotalamt.ClientID %>');
       
   if (txtdsamt.value != txtpcamt.value)
        {
            if (confirm("The Amount in Deposite Slip and Physical Count is not equal. Do you want to continue ?")==true)
                if (Page_ClientValidate()== true)
                  {
                   return true;
                  }
                   else
                  {
                   return false;
                  }
		else 
			return false;
        }
        else
        {
            if (Page_ClientValidate()== true)
              {
               return true;
              }
               else
              {
               return false;
              }
        }
   }
  
  function checkint(o){
   if (isEmpty(o))
        return 0;
        else
        return o;
  }
  
   function isEmpty(s)
   {
      return ((s == null) || (s.length == 0) || (s == 'NaN'))
   }
   
    function LoadListItems(id,type,ddlid)
    {
        
          
        if (type=='B'){             
            var hdnbrid = document.getElementById("bastopid_hdnbranchid");            
            hdnbrid.value = id ;
        }
       
        if (type=='C'){             
            var hdnbc = document.getElementById("bastopid_hdnbillcustid");
            hdnbc.value = id ;
            
            var hdnbrid = document.getElementById("bastopid_hdnbranchid");  
            var newtype =  type + hdnbrid.value + 'Z' ;
            type = newtype;            
            
        }
//        if (type=='D'){
//            var hdncustid = document.getElementById("bastopid:hdncustomerid");
//            hdncustid.value = id ;
//        }
       if (type=='D'){    
            var txtstop = document.getElementById('<%=txtstop.ClientID %>');  
            var rbid = getCheckedRadio();
            var hdnbrid = document.getElementById("bastopid_hdnbranchid");  
            var hdnbc = document.getElementById("bastopid_hdnbillcustid");
            var hdncustid = document.getElementById("bastopid_hdncustomerid");          
            
            var nval = checkint(hdnbrid.value)          
           
            if (nval=='0'){
                alert("Please Select Branch");
                return false;
            }
            
            var nvalbc = checkint(hdnbc.value)           
          
            if (nvalbc=='0'){
                alert("Please Select Bill To Customer");
                return false;
            }
            
            var nvalc = checkint(hdncustid.value)           
           
            if (nvalc=='0'){
                alert("Please Select  Customer");
                return false;
            }            
            
//            alert(' stop value ' + txtstop.value);
//            alert('branchid ' + hdnbrid.value);
//            alert(' billing custoemr ' + hdnbc.value);
//            alert(' customer id ' + hdncustid.value);   
//            alert('radio buttion ' + rbid);
            var newtype =  type + hdnbrid.value + 'Z' + hdnbc.value + 'Z' + hdncustid.value + 'Z' + rbid + 'Z' + checkint(txtstop.value) ;
            type = newtype;

             document.body.style.cursor="wait";
           }
                
            StartAsyncCall(type+id,ddlid);
        
        
    }
    function getCheckedRadio() {
           var radioButtons = document.getElementsByName('bastopid_rdbrinksid');            
            for (var x = 0; x < radioButtons.length; x ++) {
              if (radioButtons[x].checked) {
//                alert("You checked " + radioButtons[x].id + " which has the value " + radioButtons[x].value);
                return (radioButtons[x].value)            
              }
            }  
      }

    
    function OnServerCallComplete(arg, ctx)    
    {
              if (ctx!='myddl')
                {
                    var idsAndNames = arg.split("~");
                    var ids = idsAndNames[0].split("|");
                    var names = idsAndNames[1].split("|");        
                    var htmlCode;        
                    RemoveddlValue(ctx)
                    var ddl = document.getElementById(ctx);
                    
                    htmlCode = document.createElement('option');        
                    ddl.options.add(htmlCode);
                    // Set the <OPTION> display text and value;
                    if (ctx=='bastopid_ddlstop'){
                        htmlCode.text = '--Select-- / BrinksId / Customer Code / Stop Name / Account No. /Hirarchy No./Dealer Code';
                        htmlCode.value = '0';        
                        }
                        else
                        {
                        htmlCode.text = '--Select--';
                        htmlCode.value = '0';                    
                        }
                    
                    for (var i=0; i < ids.length; i++)      
                    {
                        htmlCode = document.createElement('option');
                        // Add the new <OPTION> node to our <SELECT> drop list
                        ddl.options.add(htmlCode);
                        // Set the <OPTION> display text and value;
                        htmlCode.text = names[i];
                        htmlCode.value = ids[i];
                    }
                    // Enable our drop down list as it
                    // should have some values now.        
                    ddl.disabled = false;
                    document.body.style.cursor="auto";
                    }
            }
     function RemoveddlValue(ddl)
        {        
          s2 = ddl;
          for( i=document.all[s2].options.length-1; i>=0; i-- ) {
                oOption = document.createElement("OPTION");
                oOption.text = document.all[s2].options[i].text;
                oOption.value = document.all[s2].options[i].value;                
                document.all[s2].options.remove(i);
          }
        }      


    function OnServerCallError(err, ctx)
    {
        alert("There was an error processing the request! Error was [" + err + "]");
    } 
    
    function OnDropListSelectChanged()
    {
        var ddl = document.getElementById('bastopid_ddlcitcustomer');
        var hdncustid = document.getElementById("bastopid_hdncustomerid");
        hdncustid.value = ddl.value;
    }
   

//-->
</script>

<table class="tan-border" width="100%" cellspacing="1" cellpadding="1" align="left">
    <tr>
        <td height="18" align="left" valign="top" class="grid-header" bgcolor="#117fc0" colspan="4">
            <label>
                Value Selected:&nbsp;</label><span id="msg">{none}</span>
            <asp:Label ID="lbltitle" ForeColor="white" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="100%">
            <table border="0" cellspacing="1" cellpadding="1" width="100%">
                <tr>
                    <td valign="top" align="left" width="5%">
                        <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span>
                    </td>
                    <td valign="top" class="style1">
                        <asp:TextBox runat="server" ID="txtcdpid" Visible="false"></asp:TextBox>
                        <asp:TextBox runat="server" ID="txtisedit" Visible="false"></asp:TextBox>
                        <asp:TextBox runat="server" ID="txtbranchid" Visible="false"></asp:TextBox>
                        <asp:TextBox runat="server" ID="txtcustomerid" Visible="false"></asp:TextBox>
                        <asp:TextBox runat="server" ID="txtstopid" Visible="false"></asp:TextBox>
                        <asp:TextBox runat="server" ID="txtbillcustid" Visible="false"></asp:TextBox>
                        <asp:HiddenField runat="server" ID="hdnbranchid"  />
                        <asp:HiddenField runat="server" ID="hdnbillcustid" />
                        <asp:HiddenField runat="server" ID="hdncustomerid"  />
                        <asp:TextBox ID="mytxtstopid" Visible="false" runat="server"></asp:TextBox>
                        <asp:HiddenField runat="server" ID="hdnnewstopid" />
                        <asp:HiddenField runat="server" ID="hdnnewbranchid" />
                        <asp:HiddenField runat="server" ID="hdnnewbillcustid" />
                        <asp:HiddenField runat="server" ID="hdnnewcustomerid" />
                        <asp:DropDownList ID="ddlbranchname" runat="server" onchange="LoadListItems(this.value,'B','bastopid_ddlbillcust');"
                            CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                        </asp:DropDownList>
                        &nbsp; <span class="normalTextSmallerBold">Bill Cust<font color="red"> <b>*</b></font></span>
                        <asp:DropDownList ID="ddlbillcust" runat="server" CssClass="fr2" onchange="LoadListItems(this.value,'C','bastopid_ddlcitcustomer');"
                            DataTextField="BillToCustomer" DataValueField="billtocustomerid">
                            <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td valign="top" align="left" width="5%">
                        <span class="normalTextSmallerBold">Customer<font color="red"> <b>*</b></font></span>
                    </td>
                    <td valign="top" width="30%">
                        <asp:DropDownList ID="ddlcitcustomer" DataTextField="customername" DataValueField="customerid" 
                            onchange="OnDropListSelectChanged();" runat="server" Width="98%" CssClass="fr2">
                            <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="10%">
                        <span class="normalTextSmallerBold">Search Stop</span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee" class="style1">
                        <asp:RadioButtonList ID="rdbrinksid" runat="server" CssClass="normalTextSmaller"
                            RepeatDirection="Horizontal" RepeatColumns="6">
                            <asp:ListItem Selected="True" Value="A">BrinksId</asp:ListItem>
                            <asp:ListItem Value="B">Customer Code</asp:ListItem>
                            <asp:ListItem Value="C">Stopname</asp:ListItem>
                            <asp:ListItem Value="D">Account No.</asp:ListItem>
                            <asp:ListItem Value="E">Hierarchy No.</asp:ListItem>
                            <asp:ListItem Value="F">Dealer Code</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td valign="top" align="left" width="10%">
                        <asp:TextBox ID="txtstop" runat="server" CssClass="fr2" Width="100" MaxLength="50"></asp:TextBox>
                    </td>
                    <td valign="top" width="30%" bgcolor="#eeeeee">
                        <a onclick="LoadListItems(1,'D','bastopid_ddlstop');">
                            <img alt="Search" src="../images/search1.gif" border="0"></a>
                        <asp:ImageButton runat="server" Visible="false" CausesValidation="false" ID="ibstop"
                            ImageUrl="../images/search1.gif" AlternateText="Search" AccessKey="S"></asp:ImageButton>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="5%">
                        <span class="normalTextSmallerBold">Stop Id<font color="red"> <b>*</b></font></span>
                    </td>
                    <td valign="top" class="style1">
                        <asp:DropDownList ID="ddlstop" runat="server" CssClass="fr2" DataTextField="stopname"
                            DataValueField="stopid" Width="567px">
                            <asp:ListItem Value="0" Text="--Select-- | BrinksId | Customer Code| Stop Name|Account No.|Hirarchy No.|Dealer Code"></asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;
                    </td>
                    <td valign="top" align="left" width="10%">
                        <span class="normalTextSmallerBold">Date of Pickup<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" width="30%">
                        <asp:TextBox ID="txtdate" runat="server" CssClass="fr2" Width="100" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                ID="retxtdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                ErrorMessage="Please enter proper start date Ex. 01/02/2005" ControlToValidate="txtdate"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" width="80%" valign="middle" align="left">
                        <table width="100%" cellpadding="0"  border="0" cellspacing="0">
                            <tr>
                                <td width="7%" >
                                    <span class="normalTextSmallerBold">Dep.Slip #<font color="red"><b>*</b></font></span>
                                </td>
                                <td width="10%">
                                     <asp:TextBox ID="txtdslipno" runat="server" Width="100" CssClass="fr2" MaxLength="20"></asp:TextBox>
                                      <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                                           Display="Dynamic" ErrorMessage="Please enter Deposite Slip No" ControlToValidate="txtdslipno"></asp:RequiredFieldValidator>
                                             <asp:RegularExpressionValidator
                                ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                ErrorMessage="Please enter only numbers" ControlToValidate="txtdslipno"
                                ValidationExpression="^\d{1,20}$"> </asp:RegularExpressionValidator>
                                </td>
                                <td width="5%">
                                    <span class="normalTextSmallerBold">Seal # <font color="red"><b>*</b></font></span>
                                </td>
                                <td width="10%">
                                    <asp:TextBox ID="txtsealno" runat="server" Width="100" CssClass="fr2" MaxLength="20"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" CssClass="normalTextSmaller"
                                     Display="Dynamic" ErrorMessage="Please enter Seal No" ControlToValidate="txtsealno"></asp:RequiredFieldValidator>
                                </td>
                                <td width="8%">
                                    <span class="normalTextSmallerBold">Scratch Card #</span>
                                </td>
                                <td width="10%">
                                     <asp:TextBox ID="txtscratchcno" runat="server" Width="100" CssClass="fr2"></asp:TextBox>
                                    
                                </td>
                                <td width="10%">
                                <span class="normalTextSmallerBold">Challan No #</span>
                                </td>
                                <td width="10%">
                                   <asp:TextBox ID="txtchallanno" runat="server" Width="100" MaxLength="50" CssClass="fr2"></asp:TextBox>
                                </td>
                                 <td width="6%" >
                                    <span class="normalTextSmallerBold">Remarks</span>
                                </td>
                                <td width="25%">
                                    <asp:TextBox ID="txtremarks" TextMode="MultiLine" MaxLength="500" runat="server" Width="275" CssClass="fr2"></asp:TextBox>
                                </td>
                                <td width="25%">
                                <span class="normalTextSmallerBold">Currency<font color="red"> <b>*</b></font></span>
                             
                             
                           <%--           <asp:DropDownList ID="DropDownList1" runat="server" CssClass="fr2" onchange="LoadListItems(this.value,'C','bastopid_ddlcitcustomer');"
                            DataTextField="currency" DataValueField="currencyid">
                            <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                        </asp:DropDownList>--%>
                                
                        <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="fr2"
                            DataTextField="currency" DataValueField="currencyid">
                        </asp:DropDownList>
                        
                        </td>
                                 <td width="19%" align="center">
                                    <asp:Button ID="btnnull" CausesValidation="false" Text="Submit Blank" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                   
                    
                </tr>
                  </table></td></tr><tr>
        <td colspan="4">
            <table border="0" cellspacing="0.5" cellpadding="0.5" width="100%">
                <tr>
                    <td height="1px" colspan="4"  width="100%" valign="bottom">
                       <%-- j<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" width="100%"
                            height="0">--%>
                            <hr color="black" style="height:1px" width="100%" size="0"   />
                    </td>
                </tr>
              <%--  <tr >
                    <td width="25%">
                        <span class="normalTextSmallerBold">Denomination%>
                            <hr color="black" style="height:1px" width="100%" size="0"   />
                    </td>
                </tr>--%>
                <tr >
                    <td width="25%">
                        <span class="normalTextSmallerBold">Denomination</span>
                    </td>
                    <td width="25%">
                        <span class="normalTextSmallerBold">Deposit Slip</span>
                        &nbsp;&nbsp&nbsp;&nbsp
                        <span class="normalTextSmallerBold">Deposit Slip Amount</span>
                    </td>
                    <td width="25%">
                        <span class="normalTextSmallerBold">Physical Count</span>
                    </td>
                    <td width="25%">
                        <span class="normalTextSmallerBold">Difference</span>
                    </td>
                </tr>
                <tr>
                    <td height="1px" colspan="4"  width="100%" valign="top">
                       <%-- <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" width="100%"
                            height="0">--%>
                            <hr color="black" style="height:1px" width="100%"   />
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;1000 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn1000" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn1000" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn1000" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff1000" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;500 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn500" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn500" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn500" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff500" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;100 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn100" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn100" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn100" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff100" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;50 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn50" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn50" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn50" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff50" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;20 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn20" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn20" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn20" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff20" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;10 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn10" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn10" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn10" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff10" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn5" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn5" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn5" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff5" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn2" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn2" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn2" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff2" MaxLength="10" ForeColor="red" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;1 Rupees</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsn1" MaxLength="10" CssClass="fr8"></asp:TextBox>
                        &nbsp;
                        <asp:Label ID="lbldsn1" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcn1" MaxLength="10" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiff1" MaxLength="10" ReadOnly="true" ForeColor="red"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="normalTextSmallerBold">&nbsp;Total Notes</span>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdsnote" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtpcnote" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtdiffnote" ForeColor="red" MaxLength="10" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="25%">
                        <span class="normalTextSmallerBold">&nbsp;Total Notes Amt</span>
                    </td>
                    <td width="25%">
                        <asp:TextBox runat="server" ID="txtdsnoteamt" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td width="25%">
                        <asp:TextBox runat="server" ID="txtpcnoteamt" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td width="25%">
                        <asp:TextBox runat="server" ID="txtdiffnoteamt" ForeColor="red" MaxLength="10" ReadOnly="true"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:CheckBox ID="cbcoins" runat="server" Text="Coins Data Entry"   
                            CssClass="normalTextSmallerBold" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4" width="100%">
                        <div id="divcoins" runat="server" style="visibility: visible" >
                            <table width="100%" border="0" cellspacing="0.1" cellpadding="0.1">
                                <tr>
                                    <td width="25%">
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5 Rupees(Coins)</span>
                                    </td>
                                    <td width="25%">
                                        <asp:TextBox runat="server" ID="txtdsc5" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc5" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td width="25%">
                                        <asp:TextBox runat="server" ID="txtpcc5" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td width="25%">
                                        <asp:TextBox runat="server" ID="txtdiffc5" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2 Rupees(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc2" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc2" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc2" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffc2" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;1 Rupee(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc1" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc1" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc1" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffc1" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;50 Paisa(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc50" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc50" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc50" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffc50" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;25 Paisa(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc25" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc25" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc25" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffc25" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;20 Paisa(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc020" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc020" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc020" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiff020" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;10 Paisa(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc010" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc010" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc010" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffc010" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5 Paisa(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc05" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc05" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc05" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffc05" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;1 Paisa(Coins)</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdsc01" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                        &nbsp;
                                        <asp:Label ID="lbldsc01" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpcc01" MaxLength="10" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffc01" MaxLength="10" ForeColor="red" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span class="normalTextSmallerBold">&nbsp;Total Coins</span>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdscoins" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtpccoins" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtdiffcoins" ForeColor="red" ReadOnly="true" MaxLength="10"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="25%">
                                        <span class="normalTextSmallerBold">&nbsp;Total Coins Amt</span>
                                    </td>
                                    <td width="25%">
                                        <asp:TextBox runat="server" ID="txtdscoinsamt" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td width="25%">
                                        <asp:TextBox runat="server" ID="txtpccoinsamt" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                                    </td>
                                    <td width="25%">
                                        <asp:TextBox runat="server" ID="txtdiffcoinsamt" ForeColor="red" MaxLength="10" ReadOnly="true"
                                            CssClass="fr8"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td width="25%">
                        <span class="normalTextSmallerBold">Total Amount</span>
                    </td>
                    <td width="25%">
                        <asp:TextBox runat="server" ID="txtdstotalamt" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td width="25%">
                        <asp:TextBox runat="server" ID="txtpctotalamt" MaxLength="10" ReadOnly="true" CssClass="fr8"></asp:TextBox>
                    </td>
                    <td width="25%">
                        <asp:TextBox runat="server" ID="txtdifftotal" ForeColor="red" ReadOnly="true" MaxLength="10"
                            CssClass="fr8"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="100%" colspan="4" align="left">
                        <asp:CheckBox ID="cbcounted" Checked="true" CssClass="normalTextSmallerBold" Text="Is Counted"
                            runat="server"  />
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="normalTextSmaller">
                        <asp:Label ID="lblm" runat="server" ForeColor="red" EnableViewState="False"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td valign="top" colspan="3">
                        <input id="lbsubmitdup" accesskey="Y" type="submit" value="Yes" name="lbsubmitdup"
                            visible="false" runat="server" style="width: 78px">
                        <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        <input id="btntoadd" accesskey="C" type="button" value="Switch to Add Mode" visible="false"
                            runat="server" causesvalidation="false" name="btnclose">
                        <input id="btnsubmit" type="button" value="View Pending Calls" causesvalidation="false"
                            name="lbsubmit" onclick="javascript:viewPending(1)" runat="server" />
                        <input id="lbncomplted" accesskey="E" type="button" value="View Completed Calls"
                            causesvalidation="false" onclick="javascript:viewComplete(1)" name="lbSave" runat="server">
                        <input id="btnno" causesvalidation="false" accesskey="N" type="button" value="No"
                            runat="server" name="btnno" visible="false" style="width: 69px">
                        <input id="btnclose" type="button" value="Close" accesskey="c" onclick="javascript:window.close();" />
                    </td>
                </tr>
                <tr>
                    <td class="normalTextSmaller" align="center" colspan="4">
                        <asp:Label ID="lblmessage" runat="server" EnableViewState="False" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                            EnableClientScript="True" ShowMessageBox="true" ShowSummary="True" HeaderText="We have found following Errors"
                            DisplayMode="BulletList"></asp:ValidationSummary >
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
