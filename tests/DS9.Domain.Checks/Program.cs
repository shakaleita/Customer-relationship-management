using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var d=new Deal(1000m);Check(d.WeightedValue==100m);Reject(()=>d.Move(DealStage.Won));d.Move(DealStage.Qualified);Check(d.WeightedValue==400m);d.Move(DealStage.Proposal);Check(d.WeightedValue==700m);d.Move(DealStage.Won);Check(d.WeightedValue==1000m);Reject(()=>d.Move(DealStage.Lost));
Console.WriteLine($"PASS: {passed} domain assertions");
