using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CameraDistanceEntityData")]
	public class CameraDistanceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraDistance";

		public CameraDistanceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

