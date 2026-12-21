using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "CompareVec3EntityData")]
	public class CompareVec3Entity : CompareEntityBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareVec3";
		public override dynamic Realm => Data.Realm;

		public CompareVec3Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
