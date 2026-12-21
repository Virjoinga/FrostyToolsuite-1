using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "UIntEntityData")]
	public class UIntEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UInt";
		public override dynamic Realm => Data.Realm;

		public UIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
