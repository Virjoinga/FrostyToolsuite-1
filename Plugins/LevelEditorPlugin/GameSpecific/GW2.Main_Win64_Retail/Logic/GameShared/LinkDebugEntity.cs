using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LinkDebugEntityData")]
	public class LinkDebugEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LinkDebug";
		public override dynamic Realm => Data.Realm;

		public LinkDebugEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

