using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SwitchPropertyLongStringEntityData")]
	public class SwitchPropertyLongStringEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SwitchPropertyLongString";
		public override dynamic Realm => Data.Realm;

		public SwitchPropertyLongStringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

