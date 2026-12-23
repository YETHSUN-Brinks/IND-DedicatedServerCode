// JScript File

////////////////////////////////FillTable//////////////////////////////////
    var serverURL;
	var DestDiv
	var _pageSize=3;
	var _DGName
	var _Img    
    function FillTableNotify(mySelect,myDiv,img,PATH,METHOD)
		{
		
		document.body.style.cursor="wait";
       //cursor:default;
		_Img = img			
		_DGName="ClientPageDataGrid1";		
		DestDiv=document.getElementById(myDiv);		
		var baseURL= PATH
		
		var url=baseURL+"'"+mySelect+"'";
		
		   if(window.XMLHttpRequest)
                      {
                         xmlhttp=new XMLHttpRequest()                         
                         xmlhttp.onreadystatechange=FillTableChanges                       
                         xmlhttp.open(METHOD,url,true)
                         xmlhttp.send(null)                        
                      }                   
                   else if (window.ActiveXObject)
                      {
                        try
                         {
                          xmlhttp= new ActiveXObject("Msxml2.XMLHTTP");
                          }
                        catch(e)
                         {
                           try
                            {
                               xmlhttp=new ActiveXObject("Microsoft.XMLHTTP")
                            }
                           catch(e){}
                        }
                         
                         if(xmlhttp)
                           {
                             try
                             {
                               xmlhttp.onreadystatechange=FillTableChanges                              
                               xmlhttp.open(METHOD,url,true)
                               xmlhttp.send()
                             }
                             catch(e){}  
                           }
                 }
          }
          
 function FillTableChanges(){   
   
    if(xmlhttp.readyState==4 && xmlhttp.status==200)
    {  
    
      DestDiv.style.visibility="visible";
      DestDiv.style.display="block"; 
      DestDiv.style.left = "285px"
      //DestDiv.style.top = parseInt(getTop(_Img)+185);
      //DestDiv.style.top = parseInt(getTop(_Img)+212);  
      DestDiv.style.top = parseInt(getTop(_Img)+193);
      //DestDiv.style.top = 250;
      var rows=xmlhttp.responseXML.selectNodes(".//TahaSchema//TahaTable");      
      var tHead=xmlhttp.responseXML.selectNodes("//@name");     
      var cols;
     
      DestDiv.innerHTML="";
      DestDiv.innerHTML="";
      var myTable='';
      myTable+='<table bgcolor="#6699cc" cellpadding=1 cellspacing=1>';
      myTable+="<tr><td><table border='0' cellpadding=1 cellspacing=1 bgcolor='white' width='600'>";
      myTable+="<tr><td colspan='4'><table width='100%' bgcolor='#6699cc'><tr><td class='tableHeaderText' width='90%'>Stop Entry Information</td>"
      myTable+="<td width='10%' align='right'><a style='cursor: hand'><img src='../Images/close.gif' onclick='sitb_hideLaye();' alt='Close'></a></td>"
	  myTable+='</tr>';
	  myTable+='</table>';  
	    for(var i=0;i<rows.length;i++)
        {                          
            try{               
                 cols=rows[i].childNodes;
                 }
                 catch(e){}
                  for(var j=0;j<6;j++)
                   {
                     myTable+='<tr>' 
                     
                     myTable+='<td width=25% class=normalTextsmallerBold valign=top >&nbsp;'                         
                     myTable+=tHead[j+2].text.replace(/_x0020_/g, " ");                  
                     myTable+='</td>'
                     myTable+='<td width=25% class=normalTextsmaller>:&nbsp;'
                       try{
                            myTable+=cols[j].text;
                          }
                       catch(e){}
                     myTable+='</td>'
                     
                     j=j+1;
                     
                     myTable+='<td width=25% class=normalTextsmallerBold valign=top >&nbsp;'                         
                     myTable+=tHead[j+2].text.replace(/_x0020_/g, " ");                  
                     myTable+='</td>'
                     myTable+='<td width=25% class=normalTextsmaller>:&nbsp;'
                       try{
                            myTable+=cols[j].text;
                          }
                       catch(e){}
                     myTable+='</td>'
                     myTable+='</tr>'
                    }
                }
                var _count=1;                 
			    myTable+='</td>'
			    
                  myTable+='</tr>'
                  
                  myTable+='<tr><td width=100% colspan=4 valign=top ><table border=0 cellpadding=1 cellspacing=0 valign=top width=100%>&nbsp;'
                   
                  myTable+='<tr><td width=25% Class="grid-headerCDP" valign=top  align=center>&nbsp;'
                  myTable+='Denomination'
                  myTable+='</td>'                  
                  myTable+='<td width=25%  colspan=2 Class="grid-headerCDP" align=center valign=top >&nbsp;'
                  myTable+='As per Deposite Slip'
                  myTable+='</td>'                  
                  myTable+='<td width=25%  colspan=2 Class="grid-headerCDP" align=center  valign=top >&nbsp;'
                  myTable+='As Per Physical Count'
                  myTable+='</td>'                  
                  myTable+='<td width=25% colspan=2 Class="grid-headerCDP" align=center valign=top >&nbsp;'
                  myTable+='Defference'
                  myTable+='</td>'                  
                  myTable+='</tr>' 
                  
                  myTable+='<tr><td width=25%  valign=top >&nbsp;'
                  myTable+=''
                  myTable+='</td>'                  
                  myTable+='<td width=10%  Class="grid-subheaderCDP" align=right valign=center >&nbsp;'
                  myTable+='Notes'
                  myTable+='</td>' 
                  myTable+='<td width=15%  Class="grid-subheaderCDP" align=right valign=center >&nbsp;'
                  myTable+='Amount'
                  myTable+='</td>'                  
                  myTable+='<td width=10%  Class="grid-subheaderCDP" align=right valign=center >&nbsp;'
                  myTable+='Notes'
                  myTable+='</td>' 
                  myTable+='<td width=15%  Class="grid-subheaderCDP" align=right valign=center >&nbsp;'
                  myTable+='Amount'
                  myTable+='</td>'
                   myTable+='<td width=10%  Class="grid-subheaderCDP" align=right valign=center >&nbsp;'
                  myTable+='Notes'
                  myTable+='</td>' 
                  myTable+='<td width=15%  Class="grid-subheaderCDP" align=right valign=center >&nbsp;'
                  myTable+='Amount'
                  myTable+='</td>'                        
                  myTable+='</tr>'       
                               
                  
                  
                  if (cols[7].text!='0' && cols[8].text!='0')
                  {
                      myTable+='<tr>'
            	      myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                      myTable+='1000 Rupees'
                      myTable+='</td>'
                                        
                      myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                      myTable+=cols[7].text
                      myTable+='</td>'
                      
                      myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                      myTable+=(cols[7].text*1000).toFixed(2)
                      myTable+='</td>'
                                        
                      myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                      myTable+=cols[8].text
                      myTable+='</td>'
                      
                      myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                      myTable+=(cols[8].text*1000).toFixed(2)
                      myTable+='</td>'      
                                        
                      myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                      myTable+=(cols[8].text - cols[7].text)
                      myTable+='</font></td>'                                        
                      
                      myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                      myTable+=((cols[8].text - cols[7].text)*1000).toFixed(2)
                      myTable+='</font></td>'  
                      myTable+='</tr>'
                  }
                  
                  if (cols[9].text!='0' && cols[10].text!='0')
                  {
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;500  Rupees '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[9].text
                  myTable+='</td>' 
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[9].text*500).toFixed(2)
                  myTable+='</td>' 
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[10].text
                  myTable+='</td>'
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[10].text*500).toFixed(2)
                  myTable+='</td>'
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[10].text - cols[9].text)
                  myTable+='</font></td>'
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[10].text - cols[9].text)*500).toFixed(2)
                  myTable+='</font></td>'  
                  myTable+='</tr>'
                  }
                  
                  if (cols[11].text!='0' && cols[12].text!='0')
                  {
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;100  Rupees '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[11].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[11].text*100).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[12].text
                  myTable+='</td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[12].text*100).toFixed(2)
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[12].text - cols[11].text)
                  myTable+='</font></td>' 
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[12].text - cols[11].text)*100).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                   if (cols[13].text!='0' && cols[14].text!='0')
                  {
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top >&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;50   Rupees '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[13].text
                  myTable+='</td>'
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[13].text*50).toFixed(2)
                  myTable+='</td>'  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[14].text
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[14].text*50).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[14].text - cols[13].text)
                  myTable+='</font></td>' 
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[14].text - cols[13].text)*50).toFixed(2)
                  myTable+='</font></td>' 
                                   
                  myTable+='</tr>'
                  }
                  
                   if (cols[15].text!='0' && cols[16].text!='0')
                  {
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;20   Rupees '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[15].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[15].text*20).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[16].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[16].text*20).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[16].text - cols[15].text)
                  myTable+='</font></td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[16].text - cols[15].text)*20).toFixed(2)
                  myTable+='</font></td>'      
                  myTable+='</tr>'
                  }
                  
                   if (cols[17].text!='0' && cols[18].text!='0')
                  {
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;10   Rupees '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[17].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[17].text*10).toFixed(2)
                  myTable+='</td>'                                    
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[18].text
                  myTable+='</td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[18].text*10).toFixed(2)
                  myTable+='</td>'    
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[18].text - cols[17].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[18].text - cols[17].text)*10).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                    if (cols[19].text!='0' && cols[20].text!='0')
                  {
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5   Rupees '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[19].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[19].text*5).toFixed(2)
                  myTable+='</td>'                                    
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[20].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[20].text*5).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[20].text - cols[19].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[20].text - cols[19].text)*5).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }

                  if (cols[21].text!='0' && cols[22].text!='0')
                  {                  
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2   Rupees '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[21].text
                  myTable+='</td>'   
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[21].text*2).toFixed(2)
                  myTable+='</td>'  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[22].text
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[22].text*2).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[22].text - cols[21].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[22].text - cols[21].text)*2).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                 
                  if (cols[23].text!='0' && cols[24].text!='0')
                  {
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;1   Rupee '
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[23].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[23].text*1).toFixed(2)
                  myTable+='</td>'   
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[24].text
                  myTable+='</td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[24].text*1).toFixed(2)
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[24].text - cols[23].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[24].text - cols[23].text)*1).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                  if (cols[37].text!='0' && cols[39].text!='0')
                  {  
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmallerBold align="right" valign=top>&nbsp;'
                  myTable+='Total Notes&nbsp;'
                  myTable+='</td>'                  
                  myTable+='<td width=10% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[37].text
                  myTable+='</td>'      
                  myTable+='<td width=15% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[38].text
                  myTable+='</td>'   
                  myTable+='<td width=10% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[39].text
                  myTable+='</td>'                  
                  myTable+='<td width=15% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[40].text
                  myTable+='</td>'                  
                  myTable+='<td width=10% Class="grid-headerCDP" valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[39].text - cols[37].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% Class="grid-headerCDP" valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[40].text - cols[38].text).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                  
                  if (cols[25].text!='0' && cols[26].text!='0')
                  {      
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5   Rupees(Coins)'
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[25].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[25].text*5).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[26].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[26].text*5).toFixed(2)
                  myTable+='</td>'
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[26].text - cols[25].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[26].text - cols[25].text)*5).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                  if (cols[27].text!='0' && cols[28].text!='0')
                  {                  
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2   Rupees(Coins)'
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[27].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[27].text*2).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[28].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[28].text*2).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[28].text - cols[27].text)
                  myTable+='</font></td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[28].text - cols[27].text)*2).toFixed(2)
                  myTable+='</font></td>'  
                  myTable+='</tr>'
                  }
                  
                  if (cols[29].text!='0' && cols[30].text!='0')
                  {  
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;1   Rupee&nbsp;(Coins)'
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right" >&nbsp;'
                  myTable+=cols[29].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right" >&nbsp;'
                  myTable+=(cols[29].text*1).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[30].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[30].text*1).toFixed(2)
                  myTable+='</td>'
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[30].text - cols[29].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[30].text - cols[29].text)*1).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                  if (cols[31].text!='0' && cols[32].text!='0')
                  {                    
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;50   Paisa&nbsp;&nbsp;&nbsp;(Coins)'
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[31].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[31].text*0.50).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[32].text
                  myTable+='</td>'
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[32].text*0.50).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[32].text - cols[31].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[32].text - cols[31].text)*0.50).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                  if (cols[33].text!='0' && cols[34].text!='0')
                  {  
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable+='&nbsp;&nbsp;&nbsp;&nbsp;25   Paisa&nbsp;&nbsp;&nbsp;(Coins)'
                  myTable+='</td>'                  
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[33].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[33].text*0.25).toFixed(2)
                  myTable+='</td>'
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=cols[34].text
                  myTable+='</td>'      
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable+=(cols[34].text*0.25).toFixed(2)
                  myTable+='</td>'      
                  myTable+='<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[34].text - cols[33].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable+=((cols[34].text - cols[33].text)*0.25).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
              }



              if (cols[51].text != '0' && cols[52].text != '0') {
                  myTable += '<tr>'
                  myTable += '<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable += '&nbsp;&nbsp;&nbsp;&nbsp;20   Paisa&nbsp;&nbsp;&nbsp;(Coins)'
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[51].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[51].text * 0.20).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[52].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[52].text * 0.20).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += (cols[52].text - cols[51].text)
                  myTable += '</font></td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += ((cols[52].text - cols[51].text) * 0.20).toFixed(2)
                  myTable += '</font></td>'
                  myTable += '</tr>'
              }
              
              
              
              
              
              
              
              if (cols[45].text != '0' && cols[46].text != '0') {
                  myTable += '<tr>'
                  myTable += '<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable += '&nbsp;&nbsp;&nbsp;&nbsp;10   Paisa&nbsp;&nbsp;&nbsp;(Coins)'
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[45].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[45].text * 0.10).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[46].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[46].text * 0.10).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += (cols[46].text - cols[45].text)
                  myTable += '</font></td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += ((cols[46].text - cols[45].text) * 0.10).toFixed(2)
                  myTable += '</font></td>'
                  myTable += '</tr>'
              }

              if (cols[47].text != '0' && cols[48].text != '0') {
                  myTable += '<tr>'
                  myTable += '<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable += '&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5   Paisa&nbsp;&nbsp;&nbsp;(Coins)'
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[47].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[47].text * 0.05).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[48].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[48].text * 0.05).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += (cols[48].text - cols[47].text)
                  myTable += '</font></td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += ((cols[48].text - cols[47].text) * 0.05).toFixed(2)
                  myTable += '</font></td>'
                  myTable += '</tr>'
              }

              if (cols[49].text != '0' && cols[50].text != '0') {
                  myTable += '<tr>'
                  myTable += '<td width=25% class=normalTextsmaller valign=top>&nbsp;'
                  myTable += '&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;1   Paisa&nbsp;&nbsp;&nbsp;(Coins)'
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[49].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[49].text * 0.01).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += cols[50].text
                  myTable += '</td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;'
                  myTable += (cols[50].text * 0.01).toFixed(2)
                  myTable += '</td>'
                  myTable += '<td width=10% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += (cols[50].text - cols[49].text)
                  myTable += '</font></td>'
                  myTable += '<td width=15% class=normalTextsmaller valign=top align="right">&nbsp;<font color="red">'
                  myTable += ((cols[50].text - cols[49].text) * 0.01).toFixed(2)
                  myTable += '</font></td>'
                  myTable += '</tr>'
              }
                  
                  if (cols[41].text!='0' && cols[43].text!='0')
                  {  
                  myTable+='<tr>'
            	  myTable+='<td width=25% class=normalTextsmallerBold valign=top align="right">&nbsp;'
                  myTable+='Total Coins&nbsp;'
                  myTable+='</td>'                  
                  myTable+='<td width=10% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[41].text
                  myTable+='</td>'      
                  myTable+='<td width=15% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[42].text
                  myTable+='</td>'   
                  myTable+='<td width=10% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[43].text
                  myTable+='</td>'                  
                  myTable+='<td width=15% Class="grid-headerCDP" valign=top align="right">&nbsp;'
                  myTable+=cols[44].text
                  myTable+='</td>'                  
                  myTable+='<td width=10% Class="grid-headerCDP" valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[43].text - cols[41].text)
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% Class="grid-headerCDP" valign=top align="right">&nbsp;<font color="red">'
                  myTable+=(cols[44].text - cols[42].text).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  }
                  
                  myTable+='<tr>'
            	  myTable+='<td width=25% Class=grid-headerCDP  align="right" valign=top>&nbsp;'
                  myTable+='Total Amount&nbsp;'
                  myTable+='</td>'                  
                  myTable+='<td width=10% align=right Class=grid-headerCDP valign=top >&nbsp;'
                  myTable+=''
                  myTable+='</td>'      
                  myTable+='<td width=15% align=right Class=grid-headerCDP valign=top >&nbsp;'
                  myTable+=cols[35].text
                  myTable+='</td>'                                    
                  myTable+='<td width=10% align=right Class=grid-headerCDP valign=top >&nbsp;'
                  myTable+=''
                  myTable+='</td> '
                  myTable+='<td width=15% align=right Class=grid-headerCDP valign=top >&nbsp;'
                  myTable+=cols[36].text
                  myTable+='</td> ' 
                  myTable+='<td width=10% align=right Class=grid-headerCDP valign=top >&nbsp;<font color="red">'
                  myTable+=''
                  myTable+='</font></td>'                  
                  myTable+='<td width=15% align=right Class=grid-headerCDP valign=top >&nbsp;<font color="red">'
                  myTable+=(cols[36].text - cols[35].text).toFixed(2)
                  myTable+='</font></td>'                  
                  myTable+='</tr>'
                  
                   myTable+='</tr></td></tr><table>'
                  
                  
                  
			    myTable+='</td></tr></table></td></tr></table>';  
			    document.body.style.cursor="auto";
			    DestDiv.innerHTML=myTable;
			 }  
 }
 
 function getTop(obj){	 
	var ref = document.getElementById(obj);
	var elmOffsetTop =0;
	ref = ref.offsetParent;
	elmOffsetTop = ref.offsetTop;	
	return elmOffsetTop;		
}
function sitb_hideLaye() {
    //var DestDiv = sitb_getLayer(obj);
	DestDiv.style.display="none";
	DestDiv.style.visibility="hidden";
}

 