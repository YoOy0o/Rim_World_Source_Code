using Verse;

namespace RimWorld
{
	public class CompTargetable_AllAnimalsOnTheMap : CompTargetable_AllPawnsOnTheMap
	{
		public override bool ValidateTarget(LocalTargetInfo target, bool showMessages = true)
		{
			if (target.Thing is Pawn pawn && pawn.IsNonMutantAnimal)
			{
				return base.ValidateTarget(target.Thing, showMessages);
			}
			return false;
		}
	}
}
