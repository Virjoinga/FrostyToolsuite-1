using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "MultilineStringEntityData")]
	public class MultilineStringEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "MultilineString";
		public override dynamic Realm => Data.Realm;

		public MultilineStringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
