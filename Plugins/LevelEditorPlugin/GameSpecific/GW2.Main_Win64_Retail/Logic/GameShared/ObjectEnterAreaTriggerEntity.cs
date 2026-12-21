using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ObjectEnterAreaTriggerEntityData")]
	public class ObjectEnterAreaTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObjectEnterAreaTrigger";
		public override dynamic Realm => Data.Realm;

		public ObjectEnterAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

