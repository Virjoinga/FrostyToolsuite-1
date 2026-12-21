using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FbProxyControllerEntityData")]
	public class FbProxyControllerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FbProxyController";

		public FbProxyControllerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

