using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "CompareAxisAlignedBoxEntityData")]
	public class CompareAxisAlignedBoxEntity : CompareEntityBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareAxisAlignedBox";
		public override dynamic Realm => Data.Realm;

		public CompareAxisAlignedBoxEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
