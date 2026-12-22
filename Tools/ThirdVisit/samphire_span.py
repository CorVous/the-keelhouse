from samphire_gate import o,s
s=s.replace('SamphireMerge','SamphireSpan').replace('new[]{"Middle","Deck","Long","Full"}','new[]{"Span2","Span3","Span4","Span6","Span10","Span16"}').replace('mode117=="Long"?1.6f:0f','float.Parse(mode117.Substring(4))')
s=s.replace('  var parts117=',r'''  System.IO.File.WriteAllText(outdir+"Original.txt",Mathf.Sqrt(driver.enterSquared[14])+" "+Mathf.Sqrt(driver.leaveSquared[14]));
  var parts117=''')
s=s.replace('if(score>120||angle==0)','if(angle==180&&p116.bias==2&&!leaving)')
(o/'SamphireSpan.cs.txt').write_text(s,encoding='utf8')
