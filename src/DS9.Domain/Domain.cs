namespace DS9.Domain;
public enum DealStage { Prospect,Qualified,Proposal,Won,Lost }
public sealed class Deal(decimal amount){
 public decimal Amount{get;}=amount>=0?amount:throw new ArgumentOutOfRangeException(nameof(amount));
 public DealStage Stage{get;private set;}=DealStage.Prospect;
 public decimal WeightedValue=>Amount*(Stage switch{DealStage.Prospect=>.1m,DealStage.Qualified=>.4m,DealStage.Proposal=>.7m,DealStage.Won=>1m,_=>0m});
 public void Move(DealStage target){
  bool valid=(Stage,target) switch{
   (DealStage.Prospect,DealStage.Qualified or DealStage.Lost)=>true,
   (DealStage.Qualified,DealStage.Proposal or DealStage.Lost)=>true,
   (DealStage.Proposal,DealStage.Won or DealStage.Lost)=>true,_=>false};
  if(!valid)throw new InvalidOperationException("Invalid stage transition");Stage=target;
 }
}
