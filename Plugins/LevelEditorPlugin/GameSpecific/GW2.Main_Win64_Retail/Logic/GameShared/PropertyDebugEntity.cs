using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PropertyDebugEntityData")]
	public class PropertyDebugEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PropertyDebug";
		public override dynamic Realm => Data.Realm;

		public PropertyDebugEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

