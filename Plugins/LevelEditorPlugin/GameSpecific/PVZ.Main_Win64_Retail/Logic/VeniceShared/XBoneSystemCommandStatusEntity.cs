using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "XBoneSystemCommandStatusEntityData")]
	public class XBoneSystemCommandStatusEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "XBoneSystemCommandStatus";
		public override dynamic Realm => Data.Realm;

		public XBoneSystemCommandStatusEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

