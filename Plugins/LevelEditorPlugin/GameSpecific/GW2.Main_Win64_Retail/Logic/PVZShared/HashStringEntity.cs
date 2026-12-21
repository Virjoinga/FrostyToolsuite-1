using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "HashStringEntityData")]
	public class HashStringEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "HashString";
		public override dynamic Realm => Data.Realm;

		public HashStringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

